K=C:/Main/Unity/Projects/TheArchOfTime/docs/ux-study/screens_full
L=${L:-en}
ev() { unity command eval "$1" --result-only 2>&1 | python -c "import sys,json
t=sys.stdin.read()
try:
  d=json.loads(t); print(d.get('result') if d.get('success',True) else t[:400])
except Exception: print(t[:400])"; }
shot() { local cam=${2:-false}; local w=${3:-1.5}; ev "return KitShots.Shot(\"$K/$1_$L.png\", $cam, ${w}f);" >/dev/null; sleep 2; for i in 1 2 3 4 5; do r=$(ev "return KitShots.Done.ToString();"); [ "$r" = "True" ] && { echo "shot $1_$L"; return; }; sleep 1; done; echo "TIMEOUT $1"; }
press() { ev "return KitShots.Press(\"$1\");"; }
vis() { ev "return KitShots.Visible() + \"| \" + KitShots.Get(\"AppController\",\"Current\");"; }
gps() { ev "KitShots.Set(\"CityGuide\",\"editorLatitude\", $1); KitShots.Set(\"CityGuide\",\"editorLongitude\", $2); KitShots.Set(\"CityGuide\",\"nextRefresh\", 0f); return \"\";" >/dev/null; sleep 2.5; ev 'KitShots.Set("CityGuide","nextRefresh", UnityEngine.Time.unscaledTime + 60f); UnityEngine.UIElements.UQueryExtensions.Query<UnityEngine.UIElements.Label>(KitShots.Root, (string)null, (string)null).ForEach(l => { if (l.text != null && l.text.Contains("(Editor)")) l.text = l.text.Replace("(Editor)", "(GPS)"); }); return "";' >/dev/null; }
