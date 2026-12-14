# usage: L=en|ro bash run.sh   (Play mode must be stopped)
S=C:/Main/Unity/Projects/TheArchOfTime/docs/ux-study/tools
cd C:/Main/Unity/Projects/TheArchOfTime
. $S/kit.sh
LANGNAME=English; [ "$L" = ro ] && LANGNAME=Romanian
Q1="Why did you found the academy?"; Q2="What did students learn at the academy?"
[ "$L" = ro ] && { Q1="De ce ai înființat academia?"; Q2="Ce învățau studenții la academie?"; }
rm -f $K/*_$L.png
DEV=$(ev 'return UnityEngine.PlayerPrefs.GetInt("dev.unlocked", 0).ToString();') # the hidden developer section: off for the shots, restored at the end
ev "UnityEngine.PlayerPrefs.DeleteKey(\"dev.unlocked\"); foreach (var k in new[]{\"notice.arcore.seen\",\"coach.scan.seen\",\"coach.gestures.seen\",\"coach.map.seen\"}) UnityEngine.PlayerPrefs.DeleteKey(k); GameProgress.ResetAll(GameMode.Free); GameProgress.ResetAll(GameMode.InCity); Localization.Set(Language.$LANGNAME); return Localization.Current.ToString();"
unity command editor.playmode start >/dev/null 2>&1
for i in $(seq 1 20); do sleep 3; r=$(ev 'return KitShots.Get("AppController","Current").ToString();' 2>/dev/null); [ "$r" = "ChoosingSite" ] && break; done; echo "state $r"; sleep 2
acad() { ev 'var c=UnityEngine.Camera.main.transform; c.position=UnityEngine.Vector3.zero; c.rotation=UnityEngine.Quaternion.Euler(38f,0f,0f); return "";' >/dev/null; }
bust() { ev 'var c=UnityEngine.Camera.main.transform; c.position=new UnityEngine.Vector3(0f,0.1f,-0.6f); c.rotation=UnityEngine.Quaternion.Euler(-4f,0f,0f); return "";' >/dev/null; }
grab() { ev 'KitShots.Set("ArchPieces","IsAimed", true); KitShots.Call("ArchPieces","Collect"); return "";' >/dev/null; sleep 3.5; }
tap() { ev "var t=(UnityEngine.Vector2)KitShots.Get(\"QuestMap\",\"target\"); KitShots.Call(\"QuestMap\",\"OnTapped\", t + new UnityEngine.Vector2($1f,$2f)); return \"\";" >/dev/null; }
typeq() { ev "UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.TextField>(KitShots.Root, \"ask-input\", (string)null).value = \"$1\"; return \"\";" >/dev/null; }
p() { press $1 >/dev/null; sleep ${2:-1}; }
# a quiz answer: right or wrong, wherever the shuffle put the right one
ans() { r=$(ev 'return KitShots.Get("QuestFlow","rightSlot").ToString();'); [ "$1" = right ] && s=$r || s=$(( (r+1)%3 )); p quiz-answer-$s 1.2; }
# freeze the app's own refresh, show a line on the In Iasi camera slip
cityline() { ev "KitShots.Set(\"AppController\",\"enabled\", false); KitShots.Call(\"AppUI\",\"SetCityAR\", $1, false, false, false, false, null); return \"\";" >/dev/null; sleep 1; }

# First launch
ev 'return KitShots.Enter("ChoosingLanguage");' >/dev/null; shot S01-language
ev 'KitShots.Enter("ChoosingSite"); KitShots.Call("AppUI","SetAnalyticsConfirmVisible", true); return "";' >/dev/null; shot S02-consent
ev 'KitShots.Call("AppUI","SetAnalyticsConfirmVisible", false); return "";' >/dev/null; shot S03-places
p btn-gear; shot S04-settings
p btn-about; shot S04b-about
ev 'var s=UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.ScrollView>(KitShots.Root, "about-scroll", (string)null); s.scrollOffset=new UnityEngine.Vector2(0f, 1000f); return "";' >/dev/null; shot S04c-about-more
ev 'var s=UnityEngine.UIElements.UQueryExtensions.Q<UnityEngine.UIElements.ScrollView>(KitShots.Root, "about-scroll", (string)null); s.scrollOffset=new UnityEngine.Vector2(0f, 99999f); return "";' >/dev/null; shot S04d-about-end
p btn-about-back; p btn-settings-back
# F13: the Editor opens Ask Sturdza by a test setting, so turn it off for this shot (the phone shows the lock line)
ev 'KitShots.Set("AppController","askOpenInEditor", false); return "";' >/dev/null
p btn-site-academy; shot S05-modes-new
p btn-mode-who; shot S05c-who-sturdza; p btn-who-close
ev 'KitShots.Set("AppController","askOpenInEditor", true); return "";' >/dev/null

# Anywhere: start, scan, adjust
p btn-mode-free 3
# the Editor asks Android for nothing: show the card as the phone does the first time (why + Google's notice)
ev 'KitShots.Call("AppUI","ShowPermissionCard", Localization.Ui("permission.textBoth"), true); return "";' >/dev/null; shot S06b-permission-card
p btn-permission-continue 4; acad; shot S08b-coach-place true
p btn-coach-start; acad; sleep 1; shot S09-scan-ground true
ev 'KitShots.Call("AppUI","SetScanHint", Localization.Ui("scan.hint")); KitShots.Call("AppUI","SetPlaceEnabled", false); return "";' >/dev/null; shot S08-scan-searching true
ev 'KitShots.Call("AppUI","SetStartingDetail", Localization.Ui("gate.waitCamera")); KitShots.Call("AppUI","ShowScreen", AppScreen.Starting); return "";' >/dev/null; shot S06-starting
ev 'string m = Localization.Ui("gate.bothIntro") + "\n\n" + Localization.Ui("gate.cameraWhy") + "\n" + Localization.Ui("gate.locationWhy") + "\n\n" + Localization.Ui("gate.bothOutro"); KitShots.Call("AppUI","SetBlocked", Localization.Ui("gate.permissionsNeeded"), m, true, true, false); KitShots.Call("AppUI","ShowScreen", AppScreen.Blocked); return "";' >/dev/null; shot S07-blocked-permissions
ev 'KitShots.Call("AppUI","SetBlocked", Localization.Ui("gate.notSupported.title"), Localization.Ui("gate.notSupported.text"), false, false, false); return "";' >/dev/null; shot S07b-blocked-unsupported
ev 'KitShots.Call("AppUI","ShowScreen", AppScreen.Scan); KitShots.Call("AppUI","SetPlaceEnabled", true); return "";' >/dev/null; sleep 1
p btn-place 2; p btn-adjust-options; acad; shot S10e-gestures-coach true
p btn-gestures-close; shot S10f-adjust-options true
p btn-adjust-fold; shot S10g-adjust-folded true; p btn-adjust-fold
p btn-adjust-fine; p tab-move; shot S10-adjust-move true
p tab-rotate; shot S10b-adjust-turn true
p tab-size; shot S10c-adjust-size true
p tab-height; shot S10d-adjust-height true
p btn-adjust-options # the slip remembers its page: leave it on Options for the next run

# Anywhere: the quest
p btn-done 2; acad; shot S11-story-greeting-1 true
p btn-sheet-primary; shot S11b-story-greeting-2 true
p btn-sheet-primary; shot S11c-seal-to-find true
ev 'var t=(UnityEngine.Transform)KitShots.Get("ArchPieces","piece"); UnityEngine.Camera.main.transform.LookAt(t.position); return "";' >/dev/null; sleep 1.5; shot S11d-collect-ready true
acad
grab; shot S12-secret-1 true
p btn-sheet-primary; shot S13-riddle-1 true
p btn-sheet-primary 1.5; shot S14h-map-help
p btn-map-help-close; shot S14-map
tap 700 -400; sleep 1; shot S14b-map-guess
p btn-map-check; shot S14c-map-miss
tap -600 500; p btn-map-check; tap 900 600; p btn-map-check 1.5; shot S14d-map-hint-circle
tap 10 5; p btn-map-check 1.5; shot S14e-map-found
p btn-map-check 3; acad; shot S15-piece-around true
grab; shot S16-knowledge-1 true
p btn-sheet-primary; shot S16b-knowledge-2 true
p btn-sheet-primary 1.5; shot S17-quiz-question true
ans right; shot S17b-quiz-answered true
p btn-quiz-next 1.5; ans wrong; shot S17c-quiz-answered-2 true
p btn-quiz-next 1.5; ans right; p btn-quiz-next 1.5; shot S18-after-quiz true
p btn-sheet-primary 1.5; shot S18b-quiz-retry true
ans right; p btn-quiz-next 1.5; ans right; p btn-quiz-next 1.5; ans right; p btn-quiz-next 1.5; shot S18c-quiz-perfect true
p btn-sheet-primary 2; grab; p btn-sheet-primary; shot S19-next-riddle true
p btn-sheet-primary 1.5; p btn-map-back; shot S19b-explore-idle true
p btn-explore-menu; shot S20-menu true
p btn-menu-progress; shot S21-progress true
p btn-progress-back; p btn-menu-leave; shot S22-leave-confirm true
p btn-leave-cancel; p btn-menu-back

# Anywhere: the finale
ev 'var m=GameMode.Free; for(int i=0;i<4;i++){GameProgress.MarkCollected(m,i);GameProgress.MarkKnowledgeRead(m,i);GameProgress.MarkQuizDone(m,i,i!=0);GameProgress.SetScore(m,i,i==0?60:(i==2?90:100));} GameProgress.MarkSealFound(m,1);GameProgress.MarkSealFound(m,2);GameProgress.MarkSealFound(m,3); KitShots.Call("QuestFlow","End"); KitShots.Call("QuestFlow","Begin", m); return "";' >/dev/null; sleep 2
grab; shot S23-secret-5 true
for n in 1 2 3 4 5 6; do p btn-sheet-primary 2.5; shot S24-finale-$n true; done
p btn-sheet-primary 2.5; acad; shot S25-explore-done true
p btn-explore-menu; p btn-menu-progress; shot S21b-progress-complete true
p btn-progress-start-over; shot S21c-start-over-confirm true
p btn-start-over-cancel; p btn-progress-back; p btn-menu-back
ev "$(tr '\n' ' ' < $S/print.cs)" >/dev/null; sleep 3; shot S26-photo-preview true
ev 'KitShots.Call("AppUI","SetPhotoPreview", (UnityEngine.Texture2D)null); return "";' >/dev/null; sleep 1

# Ask Sturdza
p btn-explore-menu; p btn-menu-leave; p btn-leave-confirm 1.5; shot S05b-modes-progress
p btn-mode-ask 5; p btn-coach-start; p btn-place 2; p btn-gestures-close; bust; shot S27-ask-adjust true
p btn-adjust-fine; p tab-height; bust; shot S27b-ask-height true; p btn-adjust-options
p btn-done 2; bust; shot S28-ask true
ev 'KitShots.Call("AppUI","SetAskRecording", true); return "";' >/dev/null; shot S29-ask-holding true
ev 'KitShots.Call("AppUI","SetAskRecording", false); return "";' >/dev/null
p btn-ask-type; shot S30-ask-typing true
p btn-ask-send; shot S30c-ask-empty true
typeq "$Q1"; shot S30b-ask-typed true
p btn-ask-send 14; shot S32-ask-answer true
p btn-ask-type; typeq "$Q2"; press btn-ask-send >/dev/null; shot S31-ask-thinking true 0.2
sleep 12; shot S32b-ask-answer-2 true
p btn-ask-menu; p btn-menu-leave; shot S33-leave-ask true
p btn-leave-confirm 1.5

# In Iasi
p btn-mode-city 4
gps 47.1650 27.5790; shot S34-guide-far
gps 47.16628 27.57781; shot S34b-guide-here
ev 'GameProgress.MarkWelcomeDone(GameMode.InCity); GameProgress.MarkSealFound(GameMode.InCity, 0); KitShots.Set("CityGuide","nextRefresh", 0f); KitShots.Enter("ChoosingMode"); KitShots.Enter("Guiding"); return "";' >/dev/null; sleep 2
gps 47.1650 27.5790; shot S35-guide-piece-far
gps 47.15925 27.58430; shot S35b-guide-piece-near
gps 47.15955 27.58455; shot S35d-guide-warmer
gps 47.15935 27.58440; shot S35c-guide-colder
p btn-show-answer 1.5; gps 47.1650 27.5790; shot S35f-guide-answer-shown
gps 47.15975 27.58470; shot S35e-guide-piece-here
ev 'KitShots.Set("CityGuide","nextRefresh", 0f); return "";' >/dev/null
p btn-open-camera 4; shot S36-city-camera-piece true
cityline 'Localization.Ui("cityar.pointCamera")'; shot S36b-city-point true
cityline 'Localization.Ui("cityar.findingFar")'; shot S36c-city-finding true
cityline 'Localization.Ui("cityar.findingNear") + ". " + Localization.Ui("cityar.findingTip")'; shot S36d-city-finding-tip true
cityline 'Localization.Ui("cityar.placingPiece")'; shot S36e-city-placing true
ev 'KitShots.Set("AppController","enabled", true); return "";' >/dev/null; sleep 1
p btn-city-menu; shot S37-city-menu true
p btn-menu-back
p btn-city-menu; p btn-menu-leave; shot S38-leave-city true
unity command editor.playmode stop >/dev/null 2>&1
[ "$DEV" = 1 ] && ev 'UnityEngine.PlayerPrefs.SetInt("dev.unlocked", 1); return "";' >/dev/null
echo "done $L: $(ls $K/*_$L.png | wc -l) shots"
