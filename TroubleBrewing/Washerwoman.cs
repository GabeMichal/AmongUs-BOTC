using BOTCMod.Enums;
using HarmonyLib;
using Reactor.Utilities;
using System.Collections.Generic;
using System.Linq;

namespace BOTCMod.TroubleBrewing
{
    internal class Washerwoman : Role
    {
        public HashSet<TaskTypes> Tasks { get; set; }
        public int DrunkTasks { get; set; }
        public bool Drunk { get; set; }
        public Washerwoman() : base()
        {
            Tasks = [];
            DrunkTasks = 0;
            Drunk = false;
            ImposterText = "Keep Doing Tasks";
            TaskText = "The more tasks you do, the more tasks you'll gain";
        }

        [HarmonyPatch(typeof(GameData), nameof(GameData.RecomputeTaskCounts))]
        public class RecomputeTasks
        {
            public static bool Prefix(GameData __instance)
            {
                __instance.TotalTasks = 0;
                __instance.CompletedTasks = 0;
                for (var i = 0; i < __instance.AllPlayers.Count; i++)
                {
                    var player = __instance.AllPlayers[i];
                    if (!player.Disconnected && player.Tasks != null && player.Object)
                    {
                        var playerC = player.PlayerId.Get();
                        if (playerC == null) continue;
                        if (playerC.IsCrewmate)
                        {
                            //var washer = playerC.CanDo<Washerwoman>();
                            //if (washer.Count > 0)
                            if (playerC.Char is Washerwoman washer)
                            {
                                __instance.TotalTasks += player.Tasks.Count;
                                __instance.CompletedTasks += washer.Tasks.Count - washer.DrunkTasks;
                            }
                            else
                            {
                                for (var j = 0; j < player.Tasks.Count; j++)
                                {
                                    __instance.TotalTasks++;
                                    if (player.Tasks[j].Complete) __instance.CompletedTasks++;
                                }
                            }
                        }
                    }
                }
                if (__instance.TotalTasks == 0) __instance.TotalTasks = 1;
                if (__instance.CompletedTasks >= __instance.TotalTasks)
                {
                    Coroutines.Start(Utils.EndGame(true, false));
                    PlayerControl.LocalPlayer.Get().Char.Rpc(CustomRPCs.EndGame, true);
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CompleteTask))]
        public class ReassignTasks
        {
            public static void Postfix(PlayerControl __instance, uint idx)
            {
                //var washers = __instance.CanDo<Washerwoman>();
                if (__instance != PlayerControl.LocalPlayer/* || !washers.Any()*/ || __instance.Get()?.Char is not Washerwoman washer) return;

                var doneTask = __instance.myTasks[(int)idx + 1];
                //foreach (var washer in washers)
                {
                    if (__instance.IsDead()) washer.Drunk = false;
                    if (washer.Drunk) washer.DrunkTasks++;
                    washer.Tasks.Add(doneTask.TaskType);
                    washer.Rpc(CustomRPCs.WasherTasks, washer.Drunk, (byte)doneTask.TaskType);
                }

                if (!__instance.AllTasksCompleted() || __instance.IsDead()) return;
                var myTasks = __instance.myTasks.ToArray().Where(t => t.TaskType != TaskTypes.None).ToList(); // (Avoid the role text)

                // Don't reroll common tasks
                List<PlayerTask> keepTasks = [];
                List<SystemTypes> taskLoc = [];
                foreach (var task in myTasks)
                {
                    if (task is ImportantTextTask) continue;
                    if (ShipStatus.Instance.CommonTasks.Select(x => x.TaskType).Contains(task.TaskType))
                    {
                        keepTasks.Add(task);
                        taskLoc.Add(task.StartAt);
                    }
                }

                // Get the list of tasks to choose from
                Dictionary<TaskTypes, List<PlayerTask>> allTasks = [];
                foreach (var sTask in ShipStatus.Instance.GetAllTasks())
                {
                    if (washer.Tasks.Contains(sTask.TaskType)) continue;
                    if (ShipStatus.Instance.CommonTasks.Select(t => t.TaskType).Contains(sTask.TaskType)) continue;
                    if (allTasks.TryGetValue(sTask.TaskType, out var currentList)) currentList.Add(sTask);
                    else allTasks[sTask.TaskType] = [sTask];
                }
                // Pick new tasks
                var newTasks = allTasks.OrderBy(x => Randy.Rand.Next()).Take(myTasks.Count - keepTasks.Count).Select(t => t.Key).ToList();
                if (newTasks.Count == 0)
                {
                    System.Console.WriteLine("No new tasks available");
                    return;
                }
                // If there's not enough tasks, conserve more
                while (keepTasks.Count + newTasks.Count < myTasks.Count)
                {
                    foreach (var t in myTasks)
                    {
                        if (keepTasks.Contains(t) || newTasks.Contains(t.TaskType)) continue;
                        keepTasks.Add(t);
                        taskLoc.Add(t.StartAt);
                        break;
                    }
                }

                // Convert to TaskInfo list and set tasks
                Il2CppSystem.Collections.Generic.List<NetworkedPlayerInfo.TaskInfo> taskList = new();
                List<byte> nTaskList = [];
                for (int i = 0; i < keepTasks.Count + newTasks.Count; i++)
                {
                    if (i >= keepTasks.Count)
                    {
                        var newTask = Randy.List(allTasks[newTasks[i - keepTasks.Count]]);
                        taskList.Add(new NetworkedPlayerInfo.TaskInfo((byte)newTask.Index, (uint)i));
                        nTaskList.Add((byte)newTask.Index);
                    }
                    if (i < keepTasks.Count)
                    {
                        taskList.Add(new NetworkedPlayerInfo.TaskInfo((byte)keepTasks[i].Index, (uint)i));
                        nTaskList.Add((byte)keepTasks[i].Index);
                    }
                }
                __instance.SetTasks(taskList);
                __instance.Data.SetTasks(nTaskList.ToArray());
                // Correct finished tasks
                for (int i = 1; i < keepTasks.Count + 1; i++)
                {
                    __instance.myTasks[i].Complete();
                    __instance.myTasks[i].StartAt = taskLoc[i - 1];
                    __instance.Data.Tasks[i - 1].Complete = true;
                }

                washer.Drunk = __instance.IsDrunk();
            }
        }
    }
}
