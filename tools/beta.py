#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Frozen-source, app-scoped OceanAngler internal beta delivery."""
import argparse,hashlib,json,os,plistlib,re,subprocess,urllib.parse,zipfile
from pathlib import Path
from asc import APP_ID,BUNDLE,Client,credentials
from storage_gate import storage_command
ROOT=Path(__file__).resolve().parents[1];RELEASE=json.loads((ROOT/'publication/release.json').read_text());VERSION=RELEASE['version'];TEAM=RELEASE['teamId'];LOCAL=ROOT/'.local/beta'

def read(path):return json.loads(path.read_text())
def write(path,value):path.parent.mkdir(parents=True,exist_ok=True);path.write_text(json.dumps(value,indent=2)+'\n')
def command(args,log):
    log.parent.mkdir(parents=True,exist_ok=True)
    with log.open('w') as output:r=subprocess.run(storage_command([str(x) for x in args],ROOT),cwd=ROOT,stdout=output,stderr=subprocess.STDOUT)
    if r.returncode:raise RuntimeError('Command failed; inspect private '+log.name)
def hash_files(base,paths):
    h=hashlib.sha256()
    for path in sorted(paths,key=lambda p:p.relative_to(base).as_posix()):
        h.update(path.relative_to(base).as_posix().encode())
        with path.open('rb') as f:
            for chunk in iter(lambda:f.read(1<<20),b''):h.update(chunk)
    return h.hexdigest()
def source_digest():
    paths=subprocess.check_output(['git','ls-files','-z','--','game/Assets','game/Packages','game/ProjectSettings','publication/release.json','tools'],cwd=ROOT).decode().split('\0')
    return hash_files(ROOT,[ROOT/p for p in filter(None,paths) if (ROOT/p).is_file()])
def tree_digest(folder):return hash_files(folder,[p for p in folder.rglob('*') if p.is_file()])
def archive_digest(folder):
    h=hashlib.sha256()
    for path in sorted((p for p in folder.rglob('*') if p.is_file()),key=lambda p:p.relative_to(folder).as_posix()):
        h.update(path.relative_to(folder).as_posix().encode());data=path.read_bytes()
        if path==folder/'Info.plist':
            value=plistlib.loads(data);value.pop('Distributions',None);data=plistlib.dumps(value,sort_keys=True)
        h.update(data)
    return h.hexdigest()
def current_commit():return subprocess.check_output(['git','rev-parse','HEAD'],cwd=ROOT,text=True).strip()
def require_clean_source():
    state=subprocess.check_output(['git','status','--porcelain','--','game','publication/release.json','tools'],cwd=ROOT,text=True)
    if state.strip():raise RuntimeError('Commit the exact game/release/tool source before freezing')
def items(client,path,query=None):
    values=[]
    for _ in range(20):
        result=client.request('GET',path,query);values.extend(result['data']);nxt=result.get('links',{}).get('next')
        if not nxt:return values
        uri=urllib.parse.urlsplit(nxt)
        if uri.netloc!='api.appstoreconnect.apple.com' or uri.scheme!='https':raise RuntimeError('Unexpected pagination origin')
        path=uri.path;query=dict(urllib.parse.parse_qsl(uri.query))
    raise RuntimeError('Incomplete pagination')
def app_client():
    c=Client();s=c.status()
    if len(s['apps'])!=1 or s['apps'][0]['id']!=APP_ID or s['apps'][0]['bundleId']!=BUNDLE:raise RuntimeError('App scope mismatch')
    return c
def find_build(client,number):
    for b in items(client,'/v1/builds',{'filter[app]':APP_ID,'limit':100}):
        if b['attributes']['version']!=number:continue
        v=client.request('GET','/v1/builds/'+b['id']+'/preReleaseVersion')['data']
        if v['attributes']['version']==VERSION:return b
    return None
def status(client,number):
    result=dict(appId=APP_ID,bundleId=BUNDLE,version=VERSION,build=number,processingState=None,buildId=None,actualInstallation='NOT_RUN')
    b=find_build(client,number)
    if b:
        detail=client.request('GET','/v1/builds/'+b['id']+'/buildBetaDetail')['data']
        result.update(buildId=b['id'],processingState=b['attributes']['processingState'],internalBuildState=detail['attributes'].get('internalBuildState'))
    return result

def native(number,label):
    require_clean_source();commit=current_commit();before=source_digest();folder=LOCAL/number;receipt=folder/'native.json'
    if receipt.exists():raise RuntimeError('Native freeze already exists; verify before reusing')
    command(['python3','tools/game.py','ios','--build',number,'--label',label],folder/'native.log')
    require_clean_source()
    if before!=source_digest() or commit!=current_commit():raise RuntimeError('Source changed while exporting; native export is not frozen')
    output=ROOT/'build'/('ios-'+number+'-'+label)
    write(receipt,dict(sourceCommit=commit,sourceDigest=before,nativeDigest=tree_digest(output),nativePath=str(output.relative_to(ROOT)),version=VERSION,build=number,bundleId=BUNDLE))
    return dict(status='NATIVE_FROZEN',sourceCommit=commit,build=number)
def verify_archive(number):
    folder=ROOT/'build'/('OceanAngler-'+number+'.xcarchive');receipt=read(LOCAL/number/'archive.json')
    if archive_digest(folder)!=receipt['archiveDigest']:raise RuntimeError('Archive changed after verification')
    return folder,receipt

def archive(number):
    require_clean_source();receipt=read(LOCAL/number/'native.json');sign=read(LOCAL/'signing.json');export=ROOT/receipt['nativePath'];folder=ROOT/'build'/('OceanAngler-'+number+'.xcarchive')
    if (receipt['sourceCommit'],receipt['sourceDigest'])!=(current_commit(),source_digest()) or receipt['nativeDigest']!=tree_digest(export):raise RuntimeError('Frozen native/source identity changed')
    if sign['appId']!=APP_ID or sign['bundleId']!=BUNDLE or sign['teamId']!=TEAM:raise RuntimeError('Signing scope mismatch')
    if folder.exists():raise RuntimeError('Archive path exists; preserve and reconcile it')
    command(['xcodebuild','-project',export/'Unity-iPhone.xcodeproj','-scheme','Unity-iPhone','-configuration','Release','-destination','generic/platform=iOS','-archivePath',folder,'-derivedDataPath',ROOT/'build/DerivedData-beta','DEVELOPMENT_TEAM='+TEAM,'CODE_SIGN_IDENTITY='+sign['certificateSha1'],'OCEAN_PROFILE_NAME='+sign['profileName'],'OCEAN_PROFILE_UUID='+sign['profileUUID'],'archive'],LOCAL/number/'archive.log')
    if source_digest()!=receipt['sourceDigest']:raise RuntimeError('Game source changed during archive')
    apps=list((folder/'Products/Applications').glob('*.app'))
    if len(apps)!=1:raise RuntimeError('Unexpected archive application count')
    app=apps[0];info=plistlib.loads((app/'Info.plist').read_bytes())
    if (info['CFBundleIdentifier'],info['CFBundleShortVersionString'],info['CFBundleVersion'])!=(BUNDLE,VERSION,number):raise RuntimeError('Archive app identity mismatch')
    command(['codesign','--verify','--deep','--strict',app],LOCAL/number/'codesign.log')
    ent=plistlib.loads(subprocess.check_output(['codesign','-d','--entitlements',':-',app],stderr=subprocess.DEVNULL))
    profile=plistlib.loads(subprocess.check_output(['security','cms','-D','-i',app/'embedded.mobileprovision'],stderr=subprocess.DEVNULL))
    if ent.get('application-identifier')!=TEAM+'.'+BUNDLE or ent.get('get-task-allow',False) or profile['UUID']!=sign['profileUUID'] or profile['Entitlements'].get('get-task-allow') is not False:raise RuntimeError('Archive entitlements/profile mismatch')
    receipt.update(status='ARCHIVE_VERIFIED',archiveDigest=archive_digest(folder),executableSha256=hashlib.sha256((app/info['CFBundleExecutable']).read_bytes()).hexdigest())
    write(LOCAL/number/'archive.json',receipt);return dict(status='ARCHIVE_VERIFIED',build=number,sourceCommit=receipt['sourceCommit'])
def distribute(client,number,upload):
    folder,receipt=verify_archive(number);sign=read(LOCAL/'signing.json');options=plistlib.loads((LOCAL/'ExportOptions.plist').read_bytes());step='upload' if upload else 'export';target=ROOT/'build'/('TestFlight-'+number+'-'+step)
    if options.get('testFlightInternalTestingOnly') is not True or options.get('manageAppVersionAndBuildNumber') is not False or options.get('teamID')!=TEAM or options.get('provisioningProfiles')!={BUNDLE:sign['profileUUID']} or options.get('method')!='app-store-connect':raise RuntimeError('Internal-only export contract changed')
    if upload:
        exported=read(LOCAL/number/'export.json')
        local_ipas=list((ROOT/'build'/('TestFlight-'+number+'-export')).glob('*.ipa'))
        if len(local_ipas)!=1 or hashlib.sha256(local_ipas[0].read_bytes()).hexdigest()!=exported['ipaSha256']:raise RuntimeError('Verified local IPA required')
        existing=status(client,number)
        if existing['buildId']:return existing
        audit_access(client,None)
        journal=LOCAL/number/'upload.json'
        if journal.exists():raise RuntimeError('Prior upload attempted; reconcile exact Apple build instead of repeating')
        write(journal,dict(status='ATTEMPTED',sourceCommit=receipt['sourceCommit'],build=number))
    if target.exists():raise RuntimeError('Distribution destination exists')
    options['destination']='upload' if upload else 'export';path=LOCAL/number/(step+'-options.plist');path.parent.mkdir(parents=True,exist_ok=True);path.write_bytes(plistlib.dumps(options))
    args=['xcodebuild','-exportArchive','-archivePath',folder,'-exportOptionsPlist',path,'-exportPath',target]
    if upload:
        auth=credentials();args+=['-authenticationKeyPath',auth['ASC_KEY_PATH'],'-authenticationKeyID',auth['ASC_KEY_ID'],'-authenticationKeyIssuerID',auth['ASC_ISSUER_ID']]
    command(args,LOCAL/number/(step+'.log'))
    if archive_digest(folder)!=receipt['archiveDigest']:raise RuntimeError('Archive payload changed during distribution')
    if upload:
        write(journal,dict(status='SUBMITTED',sourceCommit=receipt['sourceCommit'],build=number));return dict(status='UPLOAD_SUBMITTED',processing='NOT_YET_VERIFIED',build=number)
    ipas=list(target.glob('*.ipa'))
    if len(ipas)!=1:raise RuntimeError('IPA count mismatch')
    with zipfile.ZipFile(ipas[0]) as ipa:
        infos=[name for name in ipa.namelist() if re.match(r'^Payload/[^/]+\.app/Info\.plist$',name)]
        if len(infos)!=1:raise RuntimeError('IPA application identity ambiguous')
        info=plistlib.loads(ipa.read(infos[0]))
        if (info['CFBundleIdentifier'],info['CFBundleShortVersionString'],info['CFBundleVersion'])!=(BUNDLE,VERSION,number):raise RuntimeError('IPA identity mismatch')
    receipt.update(ipaSha256=hashlib.sha256(ipas[0].read_bytes()).hexdigest(),ipaBytes=ipas[0].stat().st_size);write(LOCAL/number/'export.json',receipt)
    return dict(status='IPA_EXPORTED',build=number,ipaSha256=receipt['ipaSha256'])

def owner_email(client):
    owners=[u for u in items(client,'/v1/users',{'filter[roles]':'ACCOUNT_HOLDER','limit':100}) if 'ACCOUNT_HOLDER' in u['attributes']['roles']]
    if len(owners)!=1 or '@' not in owners[0]['attributes']['username']:raise RuntimeError('Owner identity ambiguous')
    return owners[0]['attributes']
def approved_users(client):
    owner=owner_email(client);approved={owner['username'].casefold():owner};requested=RELEASE.get('internalTesterEmails',[])
    if not isinstance(requested,list) or any(not isinstance(email,str) or '@' not in email for email in requested):raise RuntimeError('Explicit internal tester list required')
    if requested:
        users=items(client,'/v1/users',{'limit':200})
        for email in requested:
            matches=[u for u in users if u['attributes']['username'].casefold()==email.casefold()]
            if len(matches)!=1:raise RuntimeError('Approved tester must already be an unambiguous App Store Connect user')
            user=matches[0];a=user['attributes']
            if not set(a.get('roles',[]))&{'ACCOUNT_HOLDER','ADMIN','APP_MANAGER','DEVELOPER','MARKETING'}:raise RuntimeError('Approved user is not eligible for internal testing')
            if not a.get('allAppsVisible') and not any(app['id']==APP_ID for app in items(client,'/v1/users/'+user['id']+'/visibleApps')):raise RuntimeError('Approved user lacks existing app access; do not expand account permissions')
            approved[email.casefold()]=a
    return approved
def audit_access(client,build,approved=None):
    allowed=set(approved_users(client) if approved is None else approved);groups=items(client,'/v1/betaGroups',{'filter[app]':APP_ID,'limit':100});access=0
    if build:
        direct=items(client,'/v1/builds/'+build+'/individualTesters',{'limit':200})
        if any(t['attributes']['email'].casefold() not in allowed for t in direct):raise RuntimeError('Unapproved direct tester has access')
    for g in groups:
        a=g['attributes'];relevant=a.get('hasAccessToAllBuilds') or (build and any(b['id']==build for b in items(client,'/v1/betaGroups/'+g['id']+'/builds')))
        if not relevant:continue
        members=items(client,'/v1/betaGroups/'+g['id']+'/betaTesters',{'limit':200})
        if not a.get('isInternalGroup') or a.get('publicLinkEnabled') or any(t['attributes']['email'].casefold() not in allowed for t in members):raise RuntimeError('Build is exposed beyond approved personal internal accounts')
        access+=1
    return dict(authorizedAccountsOnly=True,approvedAccountCount=len(allowed),accessibleGroups=access)
def self_only(client,number):
    state=status(client,number)
    if state['processingState']!='VALID' or state.get('internalBuildState') not in ('READY_FOR_BETA_TESTING','IN_BETA_TESTING'):return state
    approved=approved_users(client);audit_access(client,state['buildId'],approved);groups=items(client,'/v1/betaGroups',{'filter[app]':APP_ID,'limit':100});name='OceanAngler Personal'
    group=next((g for g in groups if g['attributes']['name']==name),None)
    if group is None:group=client.request('POST','/v1/betaGroups',payload={'data':{'type':'betaGroups','attributes':{'name':name,'isInternalGroup':True,'publicLinkEnabled':False,'hasAccessToAllBuilds':False},'relationships':{'app':{'data':{'type':'apps','id':APP_ID}}}}})['data']
    if not group['attributes']['isInternalGroup'] or group['attributes'].get('publicLinkEnabled'):raise RuntimeError('Group not internal-only')
    path='/v1/betaGroups/'+group['id'];members=items(client,path+'/betaTesters')
    if any(m['attributes']['email'].casefold() not in approved for m in members):raise RuntimeError('Personal group has an unapproved member')
    for email,user in approved.items():
        if any(m['attributes']['email'].casefold()==email for m in members):continue
        testers=items(client,'/v1/betaTesters',{'filter[apps]':APP_ID,'filter[email]':email})
        if len(testers)>1 or any(t['attributes']['email'].casefold()!=email.casefold() for t in testers):raise RuntimeError('Ambiguous tester')
        if testers:client.request('POST',path+'/relationships/betaTesters',payload={'data':[{'type':'betaTesters','id':testers[0]['id']}]})
        else:client.request('POST','/v1/betaTesters',payload={'data':{'type':'betaTesters','attributes':{'email':email,'firstName':user.get('firstName'),'lastName':user.get('lastName')},'relationships':{'betaGroups':{'data':[{'type':'betaGroups','id':group['id']}]}}}})
    if not any(b['id']==state['buildId'] for b in items(client,path+'/builds')):client.request('POST',path+'/relationships/builds',payload={'data':[{'type':'builds','id':state['buildId']}]})
    members=items(client,path+'/betaTesters');assigned=any(b['id']==state['buildId'] for b in items(client,path+'/builds'))
    if len(members)!=len(approved) or {m['attributes']['email'].casefold() for m in members}!=set(approved) or not assigned:raise RuntimeError('Personal account assignment not verified')
    return dict(state,**audit_access(client,state['buildId'],approved),status='SELF_ONLY_GROUP_READY',groupId=group['id'],testerCount=len(members),assignedBuild=True)
def notes(client,number):
    state=status(client,number)
    if not state['buildId']:return state
    description='海洋小钓手私人开发测试。钓鱼、积分、存档、图鉴、装备和任务已接入；3D内容仍为早期候选，儿童试玩、实际手机画面、触控与长时间性能尚未完成验收。'
    whatsnew='本次整合记录成功后的转向放流、18项任务指引、独立音效与探索音乐、海湾倒影和连续岸线，修复鱼体口部/鳍纹、礁石与标题显示。图鉴新增12物种学名、辨识及自然栖息环境、滚动详情与视角重置。请检查首屏颜色、近景口鳍、水上/水下和滚动文字；测试抛竿、张力、记录放流、后台恢复及重开后进度。观察或返回页面后应保持暂停，主动继续才恢复；音乐默认关闭，可在设置开启。仅首鱼、首套钓组和首海湾是独立源模型候选，其余模型/海域仍为样板，观察生物尚未进入场景。当前包的实际手机/iPad画面、触控、听感与20分钟性能未验，科学/美术及儿童试玩未完成；仅本人内部测试。'
    if number=='4':
        whatsnew='本次加入首海湾三条环境鱼群、抛投与鱼接近拟饵/收鱼的分阶段表现；环境鱼不参与奖励。首蓝鳍鲹调整灰银/灰铜皮肤、蓝黑斑、鳍色与比例，并修正当前采样下的近景块状阴影。图鉴、18任务、音频、记录后转向放流和后台暂停继续保留，未调整积分或随机概率。请检查首次进入与图鉴返回时颜色，抛竿到放流全过程的鱼线/拟饵连接，暂停/后台后主动继续、重开后存档，水上/水下与长文字。音乐默认关闭。仅首鱼、首套钓组和首海湾是独立源模型候选，其余模型/海域仍为样板，保护观察交互未完成。美术/科学、儿童试玩、实际iPhone/iPad画面、触控、听感和20分钟性能尚未验收；本包仅本人内部测试。'
    if number=='5':
        whatsnew='本次加入三种保护观察对象的独立图鉴、主动观察和记录；保护生物只供观察，不进入钓鱼或积分奖励。近海航道加入独立海床、岩岛、植物和系泊艇候选，共用水上/水下观察，海域切换只创建当前环境。请在自然解锁海域后检查反复往返、换角度、暂停/减弱动态、记录后重开，以及原有抛竿到记录放流、积分、装备和音频设置。观察页面离开或退后台后须主动继续；音乐默认关闭。首次成功记录保护观察会升级本地存档，旧build 4不能读取该新存档，请继续使用本版，不删档降级。三种观察形体仍是A0样板，近海岛形/材质边界和重复岩体/叶片尚需完善，陆坡及其他鱼种/钓具仍需完整制作；并未达到最终拟真美术。实际iPhone/iPad触控、画面、听感、20分钟性能、儿童/科学/用户和A1–A3验收仍待完成；仅本人内部测试，积分和随机概率未改。'
    if number=='6':
        whatsnew='本次加入沉浸式页面层级：游玩保留暂停、当前动作和必要收线仪表；首页、海域装备准备、图鉴、任务、设置与退出确认分层进入，收鱼信息移到底部。图形触控配中文短标签并支持左右手，打开页面或退后台取消按住，主动继续才恢复。三海域均接入独立源候选，陆坡新增峡谷、研究潜器和测量艇；蓝鳍鲹修正眼口与薄鳍，首套钓组新增滚线轮、连续绕线、可见主轴及鉴赏。请检查菜单往返、长文滚动、控线中暂停与后台、抛竿到记录放流的鱼线和近景，并重开核对原有积分、鱼获、任务、装备与设置；不要卸载或清档。旧build 5进度应保留，首次保护观察仍升级存档，旧build 4不能读取新版进度。本次不调整积分或随机概率，音乐默认关闭。模拟器程序流程已验证，仍不代表真机触控、听感、20分钟性能或儿童体验。其他鱼种、钓具和观察形体仍有样板，全部海域及首套模型仍未通过最终拟真美术、科学及用户验收；仅本人内部测试。'
    if number=='7':
        whatsnew='本次补齐沉浸式界面的休息提醒：实际游玩累计约15分钟后，在原边缘提示和暂停菜单显示提醒，点“休息好了，继续”才开始下一周期；普通页面往返不会清除提醒。等待提示仍会淡出，没有增加常驻遮挡。保留build 6的分层首页、海域装备准备、图鉴、任务、设置、统一退出确认和图形触控，支持左右手。请检查菜单往返、暂停/后台后主动继续、正常抛竿到记录放流，并重开核对已有积分、鱼获、装备、任务及设置；不要卸载或清档。双端模拟器真实计时和流程已验证，仍不代表实际iPhone/iPad触控、听感或20分钟性能通过。音乐默认关闭，积分和随机概率未改。首鱼、首套钓组和三海域仍为候选，其他鱼种、钓具及观察形体仍有样板；拟真美术、用户/科学和儿童验收尚未完成。仅本人内部测试，旧build 4不能读取首次保护观察后升级的存档，请继续使用新版。'
    if number=='8':
        whatsnew='本次细化首条蓝鳍鲹胸鳍与远距鳍面：近景保留实体鳍条，远距减少细小线条闪烁；身体调整为较中性的灰银/灰铜，保留蓝色鳍与斑点。控线仪表增加深色描边，亮沙背景更易读，未新增常驻面板。保留分层首页、准备、图鉴、任务、设置、统一退出、左右手图形触控和约15分钟的休息提醒；游玩中央留给鱼与场景。请测试正常抛竿到记录放流，控线中暂停/后台后主动继续，页面往返及左右手按钮，并重开核对原积分、鱼获、装备、任务和设置；不要卸载或清档。音乐默认关闭，积分和随机概率未改。双端模拟器流程已通过，仍不代表真机触控、儿童理解或20分钟性能合格。首鱼、首套钓组、三海域仍为美术候选，其他物种/钓具/观察形体仍有样板，塑料感与自然游动仍需完善；用户/科学/儿童和最终拟真美术未验收。仅本人内部测试；首次保护观察升级后的进度旧build 4不能读取，请继续使用新版。'
    if number=='9':
        whatsnew='本次加入本人测试用开发者模式：首页或暂停→设置→家长区与隐私→验证→开发者模式→开启并确认。零积分即可体验全部三海域、二十钓具、三种保护观察及十二鱼种图鉴模型；钓鱼、记录与任务仍按真实玩法进行，不伪造积分。测试进度与正常进度分别保存，关闭恢复原正常进度和积分门槛，重开保留上次模式；切换成功回准备并保持暂停，正常游玩不增加模式常驻面板。请测试开关、取消、重启、全部入口与记录放流，不要卸载或清档。另修复蓝鳍鲹模型更新后的眼口与鳍面材质绑定和切换后返回旧确认页问题，整理手机确认页提示。双端模拟器检查不代表真机触控、儿童体验或20分钟性能通过。音乐默认关闭，正常积分规则和随机概率未改；其余成品模型、最终拟真美术、用户/科学/儿童及双真机仍待验。仅本人内部测试。'
    if RELEASE.get('whatsNew'):whatsnew=RELEASE['whatsNew']
    for resource,parent,identifier,relation,field,text in [('betaAppLocalizations','apps',APP_ID,'app','description',description),('betaBuildLocalizations','builds',state['buildId'],'build','whatsNew',whatsnew)]:
        path='/v1/'+parent+'/'+identifier+'/'+resource;existing=items(client,path);match=next((x for x in existing if x['attributes']['locale']=='zh-Hans'),None);attributes={field:text}
        if resource=='betaAppLocalizations':attributes['feedbackEmail']='arthur.wang.wsx@gmail.com'
        if match:client.request('PATCH','/v1/'+resource+'/'+match['id'],payload={'data':{'type':resource,'id':match['id'],'attributes':attributes}})
        else:client.request('POST','/v1/'+resource,payload={'data':{'type':resource,'attributes':dict(attributes,locale='zh-Hans'),'relationships':{relation:{'data':{'type':parent,'id':identifier}}}}})
        verified=next(x for x in items(client,path) if x['attributes']['locale']=='zh-Hans')
        if verified['attributes'][field]!=text:raise RuntimeError('Notes did not persist')
    return dict(state,notes='VERIFIED',feedbackEmail='arthur.wang.wsx@gmail.com')
def main():
    p=argparse.ArgumentParser();p.add_argument('action',choices=['native','archive','export','upload','status','self','notes']);p.add_argument('--build',default=RELEASE['build']);p.add_argument('--label',default='a');p.add_argument('--apply',action='store_true');a=p.parse_args()
    if a.build!=RELEASE['build'] or not a.build.isdigit() or not a.label.isalnum():raise RuntimeError('Use the committed release build and a simple export label')
    if a.action!='status' and not a.apply:print(json.dumps(dict(status='PREVIEW',action=a.action,build=a.build,requires='--apply')));return
    if a.action=='native':result=native(a.build,a.label)
    elif a.action=='archive':result=archive(a.build)
    else:
        c=app_client()
        if a.action=='status':result=status(c,a.build)
        elif a.action=='self':result=self_only(c,a.build)
        elif a.action=='notes':result=notes(c,a.build)
        else:result=distribute(c,a.build,a.action=='upload')
    print(json.dumps(result,ensure_ascii=False,indent=2))
if __name__=='__main__':
    try:main()
    except Exception as e:print(json.dumps(dict(status='BETA_STEP_NOT_CONFIRMED',errorType=type(e).__name__,detail='Inspect private step logs and live Apple state before retrying.')));raise SystemExit(1)
