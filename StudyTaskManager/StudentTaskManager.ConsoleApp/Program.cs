using StudentTaskManager.Core.Models;
using StudyTaskManager;


clsStudyTaskManager tm = new clsStudyTaskManager();

// Sample tasks let us review the menu and task table while developing.
clsStudyTask task1 =  tm.AddTask("Study merge sort" , description:"Trace the merge step and solve two exercises.");
clsStudyTask task2 =  tm.AddTask("Revise merge sort");
clsStudyTask task3 =  tm.AddTask("Quiz on merge sort");

task1.AddSubTask("Review the merge operation");
task1.AddSubTask("Trace an example");


;

MainMenu.LaunchMenuOption(tm);
