 static int NativeSwitch(IntPtr window){
 if(GetForegroundWindow()!=window||!Match(window))return 0;
 if(SearchBox(window)!=null)return 0;
 Forms.SendKeys.SendWait("^+p");
 var elapsed=System.Diagnostics.Stopwatch.StartNew();
 bool typed=false;
 long openedAt=-1;
 int attempts=0;
 int pending=0;
 try{
 while(elapsed.ElapsedMilliseconds<3100){
 System.Threading.Thread.Sleep(65);
 if(GetForegroundWindow()!=window)return 0;
 try{
 var input=SearchBox(window);
 if(input==null)continue;
 if(!typed){
 object vp;
 if(!input.TryGetCurrentPattern(ValuePattern.Pattern,out vp))continue;
 var value=(ValuePattern)vp;
 if(value.Current.IsReadOnly)continue;
 string query=value.Current.Value;
 if(query.Length==0)value.SetValue("theme");
 else if(query!="theme")return 0;
 typed=true;
 continue;
 }
 var root=TreeWalker.ControlViewWalker.GetParent(input);
 if(root==null)continue;
 var rows=root.FindAll(TreeScope.Descendants,new PropertyCondition(AutomationElement.ControlTypeProperty,ControlType.ListItem));
 foreach(AutomationElement row in rows){
 string label=System.Text.RegularExpressions.Regex.Replace(row.Current.Name??"",@"\s+"," ").Trim();
 if(row.Current.IsOffscreen)continue;
 object action;
 if(label=="主题 Codex"||label=="Theme Codex"||label=="Themes Codex"||label=="主题"||label=="Theme"){
 if(attempts>=2||(openedAt>=0&&elapsed.ElapsedMilliseconds-openedAt<620))continue;
 if(GetForegroundWindow()!=window)return 0;
 object selected;
 bool active=row.TryGetCurrentPattern(SelectionItemPattern.Pattern,out selected)&&((SelectionItemPattern)selected).Current.IsSelected;
 if(active&&GetForegroundWindow()==window){
 Forms.SendKeys.SendWait("{ENTER}");
 }else if(row.TryGetCurrentPattern(InvokePattern.Pattern,out action)&&GetForegroundWindow()==window){
 ((InvokePattern)action).Invoke();
 }else continue;
 attempts++;openedAt=elapsed.ElapsedMilliseconds;
 break;
 }
 int mode=Command(label);
 if(mode==0||attempts==0)continue;
 if(pending!=0&&pending!=mode)return 0;
 if(row.TryGetCurrentPattern(InvokePattern.Pattern,out action)&&GetForegroundWindow()==window){
 pending=mode;((InvokePattern)action).Invoke();return mode;
 }
 if(row.TryGetCurrentPattern(SelectionItemPattern.Pattern,out action)&&((SelectionItemPattern)action).Current.IsSelected&&GetForegroundWindow()==window){
 pending=mode;Forms.SendKeys.SendWait("{ENTER}");return mode;
 }
 }
 }catch(ElementNotAvailableException){
 // Reacquire the focused menu on the next pass. Never repeat an ambiguous final action.
 if(pending!=0)return 0;
 }
 }
 return 0;
  }finally{
 if(typed&&pending==0&&GetForegroundWindow()==window){
 try{
 var box=SearchBox(window);
 object pattern;
 if(box!=null&&box.TryGetCurrentPattern(ValuePattern.Pattern,out pattern)&&((ValuePattern)pattern).Current.Value=="theme"&&GetForegroundWindow()==window)Forms.SendKeys.SendWait("{ESC}");
 }catch(ElementNotAvailableException){}
 }
 }
 }
