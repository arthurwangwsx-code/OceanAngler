# OceanAngler · 海洋小钓手

2026-12-01 当前内部版本：0.2.0（10）已通过Apple处理并加入本人授权两账号的内部TestFlight组，包含arthur.wang.wsx@gmail.com（邀请待接受）。默认轻松钓、记录再钓、发现／纪录回馈及 HUD／鱼模型复用已接入；手机／平板模拟器各20条、4219／3953分，开发者模式各3次独立进程验证零积分全内容及正常／测试进度隔离。冻结游戏源码668a242，92项规则与9项定向流程检查通过，启动等待修正后20轮已重跑通过。见[本轮玩法、模式入口与实际画面](docs/52-joyful-fishing-release.md)、[发行回执](reports/testflight-0.2.0-10.json)。个人手机未操作，实际TestFlight安装、真机流畅度、儿童／科学和最终美术仍待验。以下为各次源码的历史验收快照，不替代本轮结果。

2026-11-26 当前模拟器冻结1615a96／d249364f／App54459264：英雄鱼内部盖面与面颊法线已局部修正，高档后方白色折痕消失，低LOD亮斑／鳃缘／塑料感仍PARTIAL。190源、88Editor、5独立Play及前后各12视角／60张Metal图通过；同包双端各3进程／58PNG，手机464／平板467检查，零积分全内容、正常／测试进度隔离、关闭／失败保护与重启通过，248份旧存档及327份其他源／导入美术字节保持。各新测试鱼获195／205分及3观察，正常仍零分；当前未重跑普通20／26轮成长。已查看12原生总览与8原图，用户／科学／儿童、OS触控、真机与完整美术未验；旧场景111像素首绘仍开放，本轮未更新个人手机或TestFlight。见[当前画面与验收范围](reports/bluefin-mouth-surface.md)。完整目标及apply保持开放。

2026-11-26 前一候选2ac60df已修复图鉴中水面遮挡透明鳍膜的问题。本人开发者模式同包双端各3进程、464检查／58帧通过，零积分使用三海域／20钓具／12图鉴模型／3观察；正常与测试进度隔离，240份旧存档和331份既有美术文件字节保持。场景首绘仍有修正前后相同的111像素差异，GPU与完整美术保持PARTIAL；本轮没有更新个人手机或TestFlight。见[实际画面与本轮验收范围](reports/underwater-fin-contour.md)。

2f10c4f基线的胸鳍柔性与普通成长验证：16骨、309源/42贴合、85 Editor/5定向Play/84个Metal视角通过；冻结2f10c4f同包手机20轮/4160分、iPad26轮/5417分，各12鱼种/18任务/20钓具/3观察及新进程恢复通过，232份旧文件保持。实际图审仍见细线/针状轮廓、鳃缘和塑料感，全部模型继续prototype；完整拟真、用户/科学/儿童及双真机仍未通过，本候选未更新TestFlight。见[实际画面与独立范围](reports/bluefin-pectoral-flex.md)。

TestFlight9历史交付及5e4模拟器记录：首页／暂停→设置→家长区与隐私→验证→开发者模式，明确开启后零积分体验三海域、二十钓具、三保护观察及十二图鉴模型；测试存档独立，关闭恢复正常进度，不增加游玩HUD。冻结5e4f970的build 9同App两端各3进程、376检查／40帧通过，222份旧进度文件字节保持；84 Editor、当时1项模式Play及12工具测试通过，手机确认页和保存失败提示已实际图审。TestFlight 9已处理并加入本人两账号组，指定邮箱INVITED；个人手机未操作；完整拟真／儿童／真机和完整产品仍PARTIAL。见[入口、实际画面与独立验收范围](reports/developer-mode.md)、[build 9测试说明](docs/47-beta9-review.md)、[真实材质绑定修复](reports/bluefin-gill-import.md)。

整体页面优化已完成本地模拟器复核：准备、图鉴列表、3D鉴赏、资料和分组设置分别承载操作，移除重复全局导航/通知及常驻侧栏，保留固定出发、来源返回、图形触控与主动继续。77Editor/14定向Play、79692d8同包双端各40页/装备帧及19游玩帧、每端104个模型帧末样本通过；HUD最高12.228%/4.526%，202份旧进度文件字节保持。首轮平板37处标题裁切失败保留，维持字号修复后最后零失败；319份源美术/模型保持。仅本地Simulator，个人手机/TF未更新；完整拟真、儿童/真实触控及双真机仍未通过。见[前后画面、录屏与验收范围](reports/immersive-pages.md)、[页面方案](docs/43-immersive-pages.md)。连续眼表局部改善见[独立范围](reports/bluefin-continuous-eye.md)，不代替完整拟真验收。

2026-11-25仪表夹具后续：控制注入失焦后稳定复现Fighting但已暂停、文字为空的前置状态，原红测保留；现先通过可见继续按钮恢复，再作边界检查，并保护恢复不重放旧收线。最终6项定向Play通过，两个仪表用例合计808次标签检查、原字号/区域/存档保护保持；462份非测试游戏文件及原生构建原件摘要不变。本轮仅测试程序集，不是新的OS触控/失焦、儿童或原生/真机资格；历史首次偶发仍不足以唯一归因，完整美术/产品及apply未完成。见[修正与边界](reports/meter-fixture.md)。以下历史记录保持各自冻结范围。

2026-11-25海湾海草候选：13个实际斑块/260株/1026片弯叶，三LOD14364/7182/2872，29非海草源对象及265份其他素材保持。194源检查、11定向Editor、整组5项Play复跑及本轮48张Metal首/重零差异通过；首次斑块遍历失败、仪表文字空引用均保留，后者根因未确认。0d143e0新包双端各19帧、正常放流180/187分，HUD最高12.228%/4.526%，109份旧进度相关文件字节保持；源对照/双端接触表及四原图查看。细叶边缘/色调/自然摆动、完整美术/其他成品模型、用户/科学/儿童/真实触控/双真机仍待验。仅本地模拟器，未更新个人手机或TestFlight，未重跑旧53轮全成长；4.8/apply及完整目标未完成。见[本轮实际画面与范围](reports/seagrass-meadow.md)。以下历史记录保留各自冻结范围。

2026-11-25当前完整成长复核：45b04aa/8f8d883b同一现有模拟器包在手机/平板各自全新隔离存档中，正常26/27轮收齐12鱼种、完成18任务、逐件装备20件钓具及3观察，4482/4710分；53次同帧重复放流无重复奖励。逐轮任务/积分独立重算、76PNG解码、新进程页面及文件一致、105份已有存档相关文件字节保留通过。平板一次2.270秒核对/捕获重叠保留排除，采用随后串行复核。仅功能内容PASS；非英雄鱼仍有样板形体，首套用户/科学/儿童、完整拟真/真实触控/双真机及完整产品仍未验。游戏源码和模型未改，未新编译或更新个人手机/TestFlight，apply未完成。见[当前实际画面与范围](reports/content-current.md)。以下历史记录保持各自冻结范围。

2026-11-25原生倒影后续：修正静止钓组浮点反馈造成的重复捕捉，8定向Editor/10项PlayMode与本轮24姿态/48张Metal零差异通过。45b04aa同一新模拟器包双端各19帧、放流180/225分；静止实际倒影次数与纹理不变、抛竿至落水刷新、水下关闭通过，HUD最高12.228%/4.526%。手机正常20轮跨三海域/两模式，20鱼获3431分及3观察，新进程页面/文件恢复一致；只遇到8鱼种，不代替全部内容或成品美术。99份旧进度相关文件字节保持，四次真实失败与旧历史审计INCOMPLETE保留。仅本地模拟器，未更新个人手机或TestFlight；首套用户审阅、其他成品模型、儿童/科学/OS触控/双真机及完整产品/apply仍未完成。见[本轮实际画面与范围](reports/reflection-native.md)。以下历史记录保持各自冻结范围。

2026-11-25移动倒影后续：修正固定镜头下钓具/拟饵变化仍复用旧倒影的问题，静止复用缓存、水下停捕，不增加HUD。真实Metal红测与修正版图像、LateUpdate/鱼线/可见性/回到水面验证通过，20项定向Editor和5项PlayMode通过。新24姿态/48图首对仍17像素/最大4差异，严格首绘PARTIAL；骨骼仅验缓存失效，移动设备成本及完整美术仍未验。本轮只有Editor，未重建新模拟器包或更新TestFlight8，不复用旧原生验收；完整产品和apply未完成。见[倒影与实际范围](reports/reflection-motion.md)。

2026-11-25水面抛竿后续：钓具移到三海域实际水面上方，拟饵先落水再下沉，短过渡切入水下；设置可固定水下，减弱动态同样固定，不增加常驻HUD。首包平色水面真实红测后修复；1317bc4同包双端各19帧／正常放流195和220分、38项定向Editor／6项PlayMode通过，HUD最高12.228%／4.526%，38份旧QA字节保留。278份原模型／源资产保持，三海域24姿态／48图仍有首绘差异，严格GPU状态PARTIAL；磁盘中断留下的一条无完成测量启动及旧历史缺口保持INCOMPLETE。仅本地模拟器，完整美术／自然观感、用户／科学／儿童、OS触控／双真机仍未验，未更新TestFlight8。见[屏录与验收范围](reports/waterline-casting.md)。

2026-11-25动作与沉浸仪表后续：七动作周期/切线与实际播放资产已修正，三档几何/骨架/九PNG保持。10定向Editor、最终六项PlayMode与656张Metal离线图通过。首包屏录发现两位数进度截断，红测复现后在原HUD范围内调整仪表宽度，字号不变；5a5936c同包双端各15帧、正常放流232/180分，HUD最高12.228%/4.526%，34份旧QA字节保留通过。双接触表及四张选定原图查看，完整自然美术、用户/科学/儿童、OS触控/双真机仍未验。仅本地模拟器，未更新TestFlight8或操作实体iPhone。见[实际画面与范围](reports/bluefin-periodic-motion.md)。

2026-11-25 build8交付：0.1.0 (8)冻结1bdfa78，60项Editor、21项完整无画面PlayMode、12项发布保护及源码CI通过。全内容30轮覆盖12鱼种/18任务/20装备并检查30次重复放流，场景重建恢复5547分/30鱼获/3观察；独立连续20轮恢复3767分/20鱼获/3观察。iOS原生冻结、签名归档、内部专用IPA与静态元数据、单次上传、Apple VALID/INTERNAL_ONLY/IN_BETA_TESTING及本人授权两账号组通过，指定邮箱邀请状态INVITED。本版累计胸鳍曲线、远距鳍面、中性体色与仪表描边，保留沉浸式分层页面、左右手和休息提醒。没有操作实体iPhone；TestFlight来源实际安装、真实触控/双设备20分钟、最终拟真美术/其他成品模型、用户/科学/儿童仍未验收，完整产品及apply未完成。见[发行回执](reports/testflight-0.1.0-8.json)。

英雄鱼体色后续：只更新原创BaseColor，全部三档几何/UV/权重、FBX及八张其他PNG保持；灰银身体偏绿减轻，蓝色鳍保留。源189条件/72薄壁、5定向Editor/2定向PlayMode和18张Metal静态对照通过；201534b同一新包双端各15帧、222/191分通过，30份旧QA主文件字节不变，HUD最高12.228%/4.526%。局部探针未采纳，首次绘制未验；塑料感/自然游动与完整拟真、用户/科学/儿童/真机仍PARTIAL，该模拟器增量当时未更新个人手机或TestFlight，后续已纳入build8。见[当前原图与验收范围](reports/bluefin-neutral-albedo.md)。

英雄鱼远距鳍面后续：近景115根实体鳍条及整个LOD0身份保留，远距两档保留16根实体轮廓鳍条、闭合薄膜与分条PBR，三档面数24664/9864/3698不增。源189条件/72薄壁、5定向Editor/2定向PlayMode、58张Metal自动LOD对照及21张透光图通过；d50f1c3同一新包双端各15帧、228/244分与28份旧QA文件保留通过。选定原图的鳍面更连续，近景细线/刚性/塑料感及完整拟真仍PARTIAL，详见[实际画面与范围](reports/bluefin-distance-fins.md)。未更新个人手机或TestFlight。

沉浸式仪表已补深色描边，保留原边缘布局及图形按钮，不增加遮挡面板。6523edf同一新原生包在手机/平板各15帧通过，203/180分，HUD最高12.228%/4.526%与修正前一致，26份旧QA主文件字节不变；双接触表与两张控线原图已查看。儿童/真实触控、真机和完整拟真美术仍未验收，仅本地模拟器，见[实际画面与范围](reports/hud-meter-contrast.md)。

胸鳍候选f2abf49已补同包双端各15帧原生沉浸流程，正常教学放流198/250分、HUD最高12.228%/4.526%；24份旧QA主存档字节不变，新进程原26条/4622分一致。双接触表及六张选定原图已查看，控线仪表白字在亮沙背景偏淡，UI视觉与美术仍PARTIAL，见[原生复核与实际画面](reports/bluefin-pectoral-native.md)。仅本地模拟器，未更新个人手机或TestFlight。

首条蓝鳍鲹胸鳍后缘曲线B已制作，A的根部碎片/细丝末端实图否决保留。源189条件/七动作35姿态/72薄壁、非胸鳍LOD0归一指纹、5定向Editor/4定向PlayMode及24张Metal HDR4×MSAA诊断通过；三LOD24664/9864/3698，原贴图字节一致。选定原图已查看，细点、刚性、塑料感和整体拟真仍PARTIAL；无新Player或个人手机/TF包，不复用旧全量/成长为本源码结论。用户/科学/儿童/A1–A3及其余成品模型未验，详见[胸鳍前后对照与范围](reports/bluefin-pectoral.md)。

休息提醒后续源码已补齐暂停/首页确认，保留最小HUD；2项定向PlayMode及7a96e47同包双端各19帧通过，真实约900秒到时、226/207分，HUD最高12.228%/4.526%。22份旧文件字节不变，新进程原26条/4622分一致；后续已纳入[本人TestFlight build 7](reports/testflight-0.1.0-7.json)，实际安装另验，儿童/真机与完整美术仍未验收。见[休息闭环及实际画面](reports/rest-reminder.md)。

首套钓组远距绕线/主轴已修补，三LOD43412/19056/8556保持原预算；13项定向PlayMode、31张Metal首/重零差异、全竿与卷线器各36帧转台通过。3fe4504冻结包双端各16帧正常教学/钓组流程通过，185/258分；20份旧QA主文件字节不变，新进程原26条/4622分一致。低档五金和材质仍待精修，美术/用户/科学/儿童/真机及完整产品未验收，未更新TestFlight，见[远距绕线、主轴与实际画面](reports/spinning-rig-winding.md)。

英雄鱼薄鳍已独立制作闭合渐薄壳、原创RGBA/PBR与实体鳍条，仍属待审候选。手机原生实图发现的收鱼结果卡遮挡已修正为底部三行；d99cd12新包双端各15帧、一条正常教学鱼与13份旧QA主文件保留通过，包含收鱼的HUD最高12.228%/4.526%。鱼模拟真、科学/用户/儿童与双真机仍未验收，本轮未更新TestFlight，见[薄鳍及沉浸收鱼原图](reports/hero-fin-tissue.md)。

首套钓组进一步改为独立凹槽滚轮、连续螺旋绕线及翻开支架，源网格、60项Editor/13项定向PlayMode、31张Metal图通过。三LOD43412/19090/8368保留43420预算；9e2b9dd新包在双端各14帧钓组、各15帧沉浸流程通过，HUD含收鱼最高12.228%/4.526%，15份旧QA主文件字节不变，新进程原4622分一致。重叠排除/串行复验及启动等待另记，美术仍PARTIAL，见[当前实际画面和未通过项](reports/spinning-rig-detail.md)。

[GitHub 开源仓库](https://github.com/arthurwangwsx-code/OceanAngler) · [完整验收总账](reports/acceptance-ledger.md)

儿童与家庭向的 3D 海洋钓鱼探索游戏。真实比例鱼类、漂亮水下世界、易懂钓具、积分成长、图鉴与放流。正式名称待商标检查。

历史完整成长验证：冻结0bea41d，同一原生包在iPhone/iPad分别25/20轮自然收齐12种鱼、完成18任务并逐一装备20件钓具，4455/3703分；新进程与OS鼠标18/18页、原三份QA文件逐字节保留通过。52项Editor及2项定向PlayMode通过，72帧接触表与15张原尺寸检查，见[完整成长和实际画面](reports/complete-content-journey.md)。非英雄鱼仍有明显A0形体，庸鲽形状/文字不符；钓具滚动/反馈随后已定向修复，见[反馈与制作提示](reports/gear-feedback-and-model-status.md)；功能收集不等于拟真模型、儿童或真机20分钟合格。

**历史内部发行记录：已具备可试玩的钓鱼/进度闭环。0.1.0 (7)已通过Apple处理并分配至本人授权账号的内部TestFlight组，纳入沉浸式页面及休息提醒闭环；[发行回执](reports/testflight-0.1.0-7.json)。个人手机未更新，本版实际安装、真实触控、真机20分钟和完整美术/产品验收未完成。**

沉浸式界面首版：实际钓鱼仅保留暂停、当前动作和收线仪表，准备/图鉴/设置移到分层页面，结束本次先确认。df6b580最终包在手机/平板各15帧定向流程通过，普通HUD占安全区最高12.034%/4.455%，准备出发按钮固定可见；原五份QA存档字节保留，新进程首页4661分一致。见[实际画面与验收范围](reports/immersive-interface.md)。图标理解、儿童/真实触控及完整美术仍待验，本轮没有更新个人手机/TestFlight。

第三海域候选已接入峡谷、原创岩层/沉积材质、研究潜器和测量艇。鉴赏按说明板宽度调整构图，游玩仍保持两按钮；2bed347新原生包在两端各21帧、一次真实放流及九份原QA主存档保留通过，新进程菜单4622分一致。构图改动有57项Editor/3项定向PlayMode覆盖，最终标题与实际画面由原生流程复核。环境与非英雄鱼仍有明显样板感，完整拟真、美术/科学/用户及真机门槛未过，详见[陆坡证据和原图](reports/continental-slope.md)。此包仅本地模拟器使用，未更新个人手机或TestFlight。

| 阅读目的 | 文件 |
|---|---|
| 完整产品、玩法、范围与交互 | [产品方案](docs/01-product.md) |
| 鱼类、装备、海域与积分 | [内容与数值](docs/02-content-and-economy.md) |
| 漂亮拟真的模型如何制作和验收 | [美术与资产标准](docs/03-art-pipeline.md) |
| 引擎、架构、AI、物理、存档与性能 | [技术方案](docs/04-technology.md) |
| 联网研究及旧项目参考 | [参考研究](docs/05-research.md) |
| 分阶段任务、投入、风险与质量 | [路线及验收](docs/06-delivery.md) |
| GitHub 开源流程 | [开源流程](docs/07-open-source.md) |
| 保护观察后续源码与存档边界 | [交互说明](docs/14-protected-observation.md)、[A0工程证据](reports/protected-observation.md) |
| App Store Connect 与本人 TestFlight | [发布流程](docs/08-testflight.md) |
| 本次候选如何在设备上复核 | [build 5设备检查](docs/16-beta5-review.md) |
| 当前真实结果 | [完整总账](reports/acceptance-ledger.md)、[移动布局与发行](reports/mobile-layout.md)、[逻辑与Mac运行](reports/progression-validation.md) |
| 当前iOS模拟器运行 | [iPhone/iPad实际流程与原图](reports/ios-simulator.md)、[重建和数据隔离](docs/19-ios-simulator-verification.md) |
| 连续游玩和暂停准备面板 | [20轮UI流程、左右手命中及读档](reports/continuous-journey.md)、[复现入口](docs/20-continuous-journey.md) |
| 沉浸式游玩与分层页面 | [页面/交互约束](docs/23-immersive-interface.md)、[双端实际画面](reports/immersive-interface.md) |
| 图鉴模型展示比例 | [动画范围、按钮净空与双端核对](reports/journal-animation-envelope.md)、[制作与复现](docs/41-journal-animation-envelope.md) |
| 钓具滚动与模型制作提示 | [定向双端检查及系统滚动边界](reports/gear-feedback-and-model-status.md) |
| 随机收齐全部鱼种、18任务和装备 | [双端完整成长与未通过项](reports/complete-content-journey.md)、[复现入口](docs/22-complete-content-journey.md) |
| 首条独立源模型 | [蓝鳍鲹候选及验收边界](reports/bluefin-art.md)、[源资产重建](art/source/bluefin/README.md) |
| 第一套完整钓组候选 | [纺车钓组与验证边界](reports/spinning-rig-art.md)、[源资产重建](art/source/spinning-rig/README.md) |
| 第二处海域与共享观察 | [近海航道、切换与验收边界](docs/15-nearshore-channel.md)、[源资产重建](art/source/nearshore-channel/README.md) |
| 第三处海域与鉴赏构图 | [陆坡制作约束](docs/24-continental-slope.md)、[源资产重建](art/source/continental-slope/README.md)、[双端证据](reports/continental-slope.md) |
| 后续岛形、土层和近景接缝 | [地形与三轴材质](docs/17-nearshore-terrain.md)、[本轮验证与原图](reports/nearshore-terrain.md) |
| 第一处独立海域候选 | [珊瑚海湾与验证边界](reports/coral-bay-art.md)、[海湾源资产重建](art/source/coral-bay/README.md) |
| 物种资料和仅观察生物 | [学名、辨识与建模交接](docs/10-species-production.md) |
| 原创音频与实际画面 | [音频控制](docs/11-feedback-audio.md)、[三档原生截图与问题](reports/integrated-native-render.md) |
| 礁岩破面修复与对照 | [源网格检查和同镜头实际游戏画面](reports/coral-bay-solid-geometry.md) |
| 鱼体表面与鉴赏标题 | [鳃盖/高光迭代、标题消失回归及实际对照](reports/bluefin-surface-and-ui.md) |
| 图鉴物种详情 | [12物种学名、辨识与窄卡片滚动](reports/journal-species.md) |
| 口部、下颌与鳍条 | [真实下唇变形、内壁和导入资产离屏检查](reports/bluefin-mouth-and-fins.md) |
| 海湾水面与倒影 | [深度顺序修复、离屏GPU对照及验收边界](reports/water-rendering.md) |
| 英雄鱼材质与阴影 | [鳍色、比例、灰银/灰铜材质、转台与水下前后对照](reports/bluefin-palette.md) |
| 随机成长节奏 | [正式选择规则的1000次模拟、解锁与收集长尾](reports/encounter-balance.md) |
| 拟饵接近与收鱼表现 | [阶段路径、嘴部鱼线、几何检查与八张离屏图](reports/fishing-encounter.md) |
| 海湾环境鱼群 | [三条现有蓝鳍鲹的游动、空间检查与离屏对照](reports/bay-school.md) |
| 岸线与沙地 | [连续陆地、沙地材质及同镜头离屏对照](reports/bay-shoreline.md) |

需求合同在 ispec/specs，首批变更在 ispec/changes/product-technical-foundation；planning/backlog.csv 管理任务。仅此目录可写，不修改赛车和枪战项目。

```sh
python3 tools/validate.py
python3 tools/storage_gate.py --expected-gib 20 -- python3 tools/game.py prepare
python3 tools/storage_gate.py --expected-gib 20 -- python3 tools/game.py tests
python3 tools/storage_gate.py --expected-gib 20 -- python3 tools/game.py mac
ASC_ENV_FILE=/path/to/private/asc.env python3 tools/asc.py status
```

代码采用 MIT；资产逐项登记，未取得可再分发许可的模型不得进入公开仓库。后续开源不包含 Unity 引擎。支持与隐私请求：arthur.wang.wsx@gmail.com。

![蓝鳍鲹源模型工作室预览：候选，尚非最终美术或游戏场景](art/previews/bluefin-anatomy/three-quarter.png)

[360度源模型转台](art/previews/bluefin-anatomy/turntable.mp4)。首条蓝鳍鲹与完整纺车钓组均有独立Blend/FBX、PBR、骨骼/动作和三档LOD；另有[钓组近景](art/previews/spinning-rig/reel.png)和[卷线器转台](art/previews/spinning-rig/turntable.mp4)。这些仍是候选，A1–A3、科学/用户审阅和真机尚未通过；其余11鱼种、其他钓具、陆坡及观察生物仍需完整制作，海湾和新近海航道也尚未通过成品美术验收。

当前开发源码包含保存成功后的转向/放流与空载竿恢复、18任务指引、12候选学名和3个仅观察目录保护，以及原创水下底音/探索音乐及独立保存的开关。初始装备20次确定性模拟、逐次重载、重复记录不加分和全装备解锁已有[逻辑证据](reports/task-journey.json)，不代表儿童首鱼时间、随机遭遇耗时或实际20次UI试玩。后续源码已接入独立保护观察交互和图鉴，三种形体仍为A0样板，完整源模型与美术验收未完成。

海湾已有独立源地形、码头、小船、岩礁/珊瑚/海草、水上/水下观察、缓存倒影与深度透射。源网格朝向/封闭、鱼体鳃缘/材质及鉴赏标题修复分别保留证据；岸线从孤立沙脊改为连接陆地的缓坡，沙地波纹与颜色分离。蓝鳍鲹新增实际向下张开的下颌、口腔内颊及逐段鳍纹，修复隔离场景首次绘制的子材质颜色异常。开发分支又加入三条复用模型的环境鱼群，固定实例、局部聚合/分离，暂停和减弱动态停止；图鉴/钓具鉴赏隐藏，背景鱼不参与结算。开发分支还加入抛投、接近、控线收鱼的阶段路径，鱼线保持到收鱼并跟随动画嘴部。蓝鳍鲹又补灰银/灰铜与蓝黑斑、蓝/浅鳍色区及较收敛的鳍比例，校准近景自阴影。保护观察阶段46项Editor、9项无画面PlayMode及Mac编译通过，源文件工程检查和Editor离屏GPU图分别审阅；当前原生窗口与实际iPhone/iPad画面、触控、听感/触觉及20分钟性能仍未通过。旧版三档Mac流程各12截图属于其历史源码，不能替代新资产的验收。

Mac构建入口为`python3 tools/game.py mac`；原生检查为`python3 tools/runtime_smoke.py --label uniquerun`，使用隔离存档，须在桌面窗口可用后实际运行并核对图像/回执。Editor离屏诊断为`python3 tools/game.py water-review --label uniquereview`，不能据此宣布玩家UI或设备通过。Unity和资产写入串行，每轮用新label保留证据；字体重建见tools/requirements.txt。

TestFlight 0.1.0 (5)冻结于a6bcf8e，在build 4基础上新增保护观察记录/存档升级、近海源资产和共享海域切换。[发行回执](reports/testflight-0.1.0-5.json)记录Apple VALID/INTERNAL_ONLY/IN_BETA_TESTING、本人两账号组和测试说明；指定邮箱邀请仍为INVITED，TestFlight实际安装启动未验。本地单设备包已更新当前iPhone至同源码build 5，不能替代TestFlight设备来源证明。按[build 5设备复核](docs/16-beta5-review.md)记录，首次成功观察升级存档后旧build 4不可读取，保持新版且不清档降级。历史[build 1](reports/testflight-0.1.0-1.json)、[build 2](reports/testflight-0.1.0-2.json)、[build 3](reports/testflight-0.1.0-3.json)、[build 4](reports/testflight-0.1.0-4.json)产物与回执保留。新构建按[冻结源码发布流程](docs/08-testflight.md)使用新build号。ASC工具另需PyJWT与cryptography，凭据显式在本机配置，不进入公开仓库。

保护观察后续源码已接入绿海龟、宽吻海豚和鲸鲨的独立观察/图鉴/存档闭环，形体仅为A0样板。首次记录才升级payload为schema 2，旧build 4会拒绝该版本以保护记录，不能以清档解决回退。此变化尚未进入上述TestFlight 0.1.0 (4)，详见[验证与限制](reports/protected-observation.md)。

2026-11-24已按要求把当前iPhone 17 Pro Max从本地build 4更新为冻结0.1.0 (5)，确认安装构建号、启动和随后同进程存活；未卸载或清档，见[当前安装回执](reports/iphone-local-0.1.0-5.md)。它不等同于TestFlight设备安装，主界面/触控、个人进度迁移和20分钟仍未验，原[build 4回执](reports/iphone-local-0.1.0-4.md)保留。

近海航道候选已接入共享水上/水下观察和按需海域切换：自有Blend/FBX/四组PBR、六组各三LOD、独立水面及复用自有系泊艇。50项Editor、10项无画面PlayMode、Mac编译和11项发布工具测试通过，12张工作室/Editor Metal原图逐张审阅。岛体轮廓、材质边界与重复岩石/叶片仍有明显样板感，不能认定拟真美术合格；当前Mac锁定，尚无本轮玩家窗口或设备画面。新候选已进入build 5。详见[近海航道证据](reports/nearshore-channel.md)。

后续开发源码e9fe2a3已更新为封闭高度场山脊、连续土层与世界三轴PBR，51项Editor、10项无画面PlayMode、Mac编译及源码CI通过；最新图形稳定性仍PARTIAL，独立Editor进程环境/颜色尚未校准。该后续源码尚未进入已发布或已安装的build 5；上段build 5结果覆盖的是前一近海候选。完整美术和真机门槛仍未通过，详见[当前地形证据](reports/nearshore-terrain.md)。

渲染平台校准后续：GPU入口明确选择Mac/iOS，记录实际目标、Gamma/Ultra、太阳/雾/探针及BC7/ASTC格式，分离平台差异与船体区域差异。51项Editor通过；最终iOS配置严格三图PASS，Mac仍PARTIAL，中间成功不覆盖其他失败。船体各槽材质对照只用于默认关闭的Editor实验，运行时未改；无新移动包或原生/真机验收，build 5不变。完整产品与apply未完成，独立receipt审计INCOMPLETE，见[校准证据](reports/render-platform-calibration.md)。

模拟器20轮结果（冻结dbaccb4）：52项Editor及12项完整PlayMode通过；同一个ARM64原生包在iPhone 17 Pro Max/iPad Air 11 M3的iOS/iPadOS 27.2各完成20轮、三项保护观察、两种退出及新进程恢复，分别3333/3444分。20张长流程和两张重启主界面逐张审阅，11张代表性原图及所有测量摘要见[连续流程证据](reports/continuous-journey.md)。修复了暂停准备页及宽布局观察页两处真实按钮遮挡，失败回执保留。

历史sim4各一次流程及32帧见[旧模拟器记录](reports/ios-simulator.md)；早期黑屏、参数、客户端超时与会话绑定失败均不删除。后续通过Device Hub只启动项目QA模拟器，新包默认无QA参数启动等待后已确认主界面。保留HDR和4×MSAA，未清档或操作其他项目设备。

模拟器包沿用配置0.1.0 (5)，源码与a6bcf8e冻结的TestFlight/Ad Hoc build 5不同，本轮无新个人手机安装或TestFlight上传。完整鱼模/钓具/海域、美术A1–A3、科学/用户/儿童、完整18任务实玩、系统触摸、最低OS及双真机20分钟仍未完成。独立receipt审计INCOMPLETE，整体及apply继续PARTIAL。

眼部新候选冻结fd23c2b：原创虹膜贴图、48段轮廓与鱼颊法线贴合，LOD0为24860三角面，未放宽25000预算。52项Editor、12项完整无画面PlayMode、八棚拍/十Editor Metal图及36帧转台检查通过。irisa新原生包两端各一次自动钓鱼/多页流程通过；手机窗口另用鼠标完成一条鱼并放流获205分，新进程恢复一致，旧双端20条/3观察/3333与3444分仍保留。原图、否决候选及状态记录竞态恢复的审计缺口见[眼部与原生证据](reports/bluefin-iris.md)；复核入口见[流程说明](docs/21-bluefin-eye-review.md)。这些检查不构成完整拟真美术、儿童或双真机验收。

嘴角/下颌修正冻结72f0cea：嘴角漂移检查、后颌46条分离皮肤边在旧模型中复现，修正后检查区域开放边为0；三LOD为24664/9864/3698。源检查、材质/动画各一项定向测试、11张棚拍、10张Editor Metal及36帧转台分别核验，新原生包两端各一次自动流程通过，187/186分。手机新进程以OS鼠标打开原205分记录和新模型；旧三份QA文件与更新前SHA完全一致，容器查询超时及替代只读取证留档。当前几何/权重已改进，明暗与造型、美术/科学/用户/儿童和真机出口仍未通过。见[下颌连续性证据](reports/bluefin-jaw-continuity.md)；[钓组样板记录](reports/spinning-rig-art.md)已补较新原生图供审阅。本轮无个人手机或TestFlight变更。
