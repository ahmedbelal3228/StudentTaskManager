using StudentTaskManager.Core.Models;
using StudyTaskManager;

clsStudyTaskManager tm = new clsStudyTaskManager();

// Sample tasks let us review the menu and task table while developing.
tm.AddTask("Study merge sort" , description:"Trace the merge step and solve two exercises.");
tm.AddTask("Revise merge sort");
tm.AddTask("Quiz on merge sort");




MainMenu.LaunchMenuOption(tm);
