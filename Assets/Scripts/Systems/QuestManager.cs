using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace NeonDreams.Systems
{
    /// <summary>
    /// Quest system for managing missions and objectives
    /// </summary>
    public class QuestManager : MonoBehaviour
    {
        #region Quest Data
        [System.Serializable]
        public class Quest
        {
            public string id;
            public string title;
            public string description;
            public QuestType type;
            public QuestGiver questGiver;
            public List<Objective> objectives;
            public QuestRewards rewards;
            public QuestState state;
            public int requiredLevel;
            
            public enum QuestType
            {
                Main,
                Side,
                Companion,
                Daily,
                Weekly
            }
            
            public enum QuestState
            {
                NotStarted,
                InProgress,
                Completed,
                Failed
            }
            
            [System.Serializable]
            public class Objective
            {
                public string id;
                public string description;
                public ObjectiveType type;
                public string targetId;
                public int requiredAmount;
                public int currentAmount;
                public bool isOptional;
                
                public enum ObjectiveType
                {
                    Kill,
                    Collect,
                    Talk,
                    GoTo,
                    Hack,
                    Escort,
                    Defend,
                    Craft,
                    UseItem
                }
            }
            
            [System.Serializable]
            public class QuestRewards
            {
                public float credits;
                public float experience;
                public List<string> items;
                public Dictionary<string, float> skillExp;
                public string unlock;
            }
            
            [System.Serializable]
            public class QuestGiver
            {
                public string name;
                public string location;
                public string portraitId;
            }
        }
        
        #endregion
        
        #region Private Variables
        private Dictionary<string, Quest> allQuests = new Dictionary<string, Quest>();
        private List<Quest> activeQuests = new List<Quest>();
        private List<Quest> completedQuests = new List<Quest>();
        private List<Quest> failedQuests = new List<Quest>();
        
        #endregion
        
        #region Unity Methods
        private void Start()
        {
            Initialize();
        }
        
        #endregion
        
        #region Initialization
        public void Initialize()
        {
            LoadQuestDatabase();
            Debug.Log($"Loaded {allQuests.Count} quests");
        }
        
        private void LoadQuestDatabase()
        {
            // Main Quests
            AddQuest(new Quest
            {
                id = "main_1",
                title = "The Hire",
                description = "A mysterious figure known as 'The Architect' has contacted you. Meet them at their office in the Corporate Sector.",
                type = Quest.QuestType.Main,
                requiredLevel = 1,
                questGiver = new Quest.QuestGiver
                {
                    name = "The Architect",
                    location = "Corporate Sector - Tower 42"
                },
                objectives = new List<Quest.Objective>
                {
                    new Quest.Objective
                    {
                        id = "obj_1",
                        description = "Travel to Corporate Sector",
                        type = Quest.Objective.ObjectiveType.GoTo,
                        targetId = "corporate_sector",
                        requiredAmount = 1
                    },
                    new Quest.Objective
                    {
                        id = "obj_2",
                        description = "Meet The Architect",
                        type = Quest.Objective.ObjectiveType.Talk,
                        targetId = "the_architect",
                        requiredAmount = 1
                    }
                },
                rewards = new Quest.QuestRewards
                {
                    credits = 500,
                    experience = 100,
                    items = new List<string> { "key_card" }
                },
                state = Quest.QuestState.NotStarted
            });
            
            AddQuest(new Quest
            {
                id = "main_2",
                title = "The Deep Web",
                description = "Investigate Omicron Innovations. Find evidence of their neural control project.",
                type = Quest.QuestType.Main,
                requiredLevel = 3,
                questGiver = new Quest.QuestGiver
                {
                    name = "The Architect",
                    location = "Unknown"
                },
                objectives = new List<Quest.Objective>
                {
                    new Quest.Objective
                    {
                        id = "obj_1",
                        description = "Travel to Undercity",
                        type = Quest.Objective.ObjectiveType.GoTo,
                        targetId = "undercity",
                        requiredAmount = 1
                    },
                    new Quest.Objective
                    {
                        id = "obj_2",
                        description = "Hack Omicron Database",
                        type = Quest.Objective.ObjectiveType.Hack,
                        targetId = "omicron_database",
                        requiredAmount = 1
                    },
                    new Quest.Objective
                    {
                        id = "obj_3",
                        description = "Collect Evidence",
                        type = Quest.Objective.ObjectiveType.Collect,
                        targetId = "evidence_chip",
                        requiredAmount = 3
                    }
                },
                rewards = new Quest.QuestRewards
                {
                    credits = 1000,
                    experience = 250,
                    skillExp = new Dictionary<string, float>
                    {
                        { "hacking", 50 },
                        { "combat", 25 }
                    }
                },
                state = Quest.QuestState.NotStarted
            });
            
            AddQuest(new Quest
            {
                id = "main_3",
                title = "The Reckoning",
                description = "Infiltrate Omicron HQ and stop their plan. This is it.",
                type = Quest.QuestType.Main,
                requiredLevel = 10,
                questGiver = new Quest.QuestGiver
                {
                    name = "The Architect",
                    location = "Unknown"
                },
                objectives = new List<Quest.Objective>
                {
                    new Quest.Objective
                    {
                        id = "obj_1",
                        description = "Infiltrate Omicron HQ",
                        type = Quest.Objective.ObjectiveType.GoTo,
                        targetId = "omicron_hq",
                        requiredAmount = 1
                    },
                    new Quest.Objective
                    {
                        id = "obj_2",
                        description = "Eliminate Security Drones",
                        type = Quest.Objective.ObjectiveType.Kill,
                        targetId = "security_drone",
                        requiredAmount = 10
                    },
                    new Quest.Objective
                    {
                        id = "obj_3",
                        description = "Defeat Corporate Guards",
                        type = Quest.Objective.ObjectiveType.Kill,
                        targetId = "corp_guard",
                        requiredAmount = 5
                    },
                    new Quest.Objective
                    {
                        id = "obj_4",
                        description = "Confront Dr. Vance",
                        type = Quest.Objective.ObjectiveType.Talk,
                        targetId = "dr_vance",
                        requiredAmount = 1
                    }
                },
                rewards = new Quest.QuestRewards
                {
                    credits = 5000,
                    experience = 1000,
                    items = new List<string> { "legendary_weapon" }
                },
                state = Quest.QuestState.NotStarted
            });
            
            // Side Quests
            AddQuest(new Quest
            {
                id = "side_1",
                title = "Street Justice",
                description = "A local gang has been harassing residents. Teach them a lesson.",
                type = Quest.QuestType.Side,
                requiredLevel = 1,
                questGiver = new Quest.QuestGiver
                {
                    name = "Local Resident",
                    location = "The Sprawl"
                },
                objectives = new List<Quest.Objective>
                {
                    new Quest.Objective
                    {
                        id = "obj_1",
                        description = "Defeat Gang Members",
                        type = Quest.Objective.ObjectiveType.Kill,
                        targetId = "gang_member",
                        requiredAmount = 5
                    }
                },
                rewards = new Quest.QuestRewards
                {
                    credits = 200,
                    experience = 50,
                    items = new List<string> { "health_stim" }
                },
                state = Quest.QuestState.NotStarted
            });
            
            AddQuest(new Quest
            {
                id = "side_2",
                title = "The Ripperdoc's Request",
                description = "Dr. Rex needs rare cyberware components from the waterfront.",
                type = Quest.QuestType.Side,
                requiredLevel = 2,
                questGiver = new Quest.QuestGiver
                {
                    name = "Dr. Rex",
                    location = "Undercity"
                },
                objectives = new List<Quest.Objective>
                {
                    new Quest.Objective
                    {
                        id = "obj_1",
                        description = "Travel to Waterfront",
                        type = Quest.Objective.ObjectiveType.GoTo,
                        targetId = "waterfront",
                        requiredAmount = 1
                    },
                    new Quest.Objective
                    {
                        id = "obj_2",
                        description = "Collect Cyberware Parts",
                        type = Quest.Objective.ObjectiveType.Collect,
                        targetId = "cyberware_parts",
                        requiredAmount = 3
                    }
                },
                rewards = new Quest.QuestRewards
                {
                    credits = 300,
                    experience = 75,
                    skillExp = new Dictionary<string, float>
                    {
                        { "medicine", 30 }
                    }
                },
                state = Quest.QuestState.NotStarted
            });
            
            AddQuest(new Quest
            {
                id = "side_3",
                title = "Netrunner Trouble",
                description = "Help a fellow hacker recover their stolen data from a corporate server.",
                type = Quest.QuestType.Side,
                requiredLevel = 3,
                questGiver = new Quest.QuestGiver
                {
                    name = "Zero",
                    location = "Undercity - Hacker Den"
                },
                objectives = new List<Quest.Objective>
                {
                    new Quest.Objective
                    {
                        id = "obj_1",
                        description = "Hack Corporate Server",
                        type = Quest.Objective.ObjectiveType.Hack,
                        targetId = "corp_server",
                        requiredAmount = 1
                    }
                },
                rewards = new Quest.QuestRewards
                {
                    credits = 400,
                    experience = 100,
                    skillExp = new Dictionary<string, float>
                    {
                        { "hacking", 50 }
                    }
                },
                state = Quest.QuestState.NotStarted
            });
            
            AddQuest(new Quest
            {
                id = "side_4",
                title = "Entertainment District Investigation",
                description = "Investigate rumors of a designer drug spreading in the club district.",
                type = Quest.QuestType.Side,
                requiredLevel = 4,
                questGiver = new Quest.QuestGiver
                {
                    name = "Police Contact",
                    location = "Unknown"
                },
                objectives = new List<Quest.Objective>
                {
                    new Quest.Objective
                    {
                        id = "obj_1",
                        description = "Travel to Entertainment District",
                        type = Quest.Objective.ObjectiveType.GoTo,
                        targetId = "entertainment_district",
                        requiredAmount = 1
                    },
                    new Quest.Objective
                    {
                        id = "obj_2",
                        description = "Talk to Club Owner",
                        type = Quest.Objective.ObjectiveType.Talk,
                        targetId = "club_owner",
                        requiredAmount = 1
                    },
                    new Quest.Objective
                    {
                        id = "obj_3",
                        description = "Eliminate Dealers",
                        type = Quest.Objective.ObjectiveType.Kill,
                        targetId = "dealer",
                        requiredAmount = 3
                    }
                },
                rewards = new Quest.QuestRewards
                {
                    credits = 600,
                    experience = 150,
                    items = new List<string> { "speed_stim" }
                },
                state = Quest.QuestState.NotStarted
            });
        }
        
        private void AddQuest(Quest quest)
        {
            allQuests[quest.id] = quest;
        }
        
        #endregion
        
        #region Quest Management
        public bool StartQuest(string questId)
        {
            if (!allQuests.ContainsKey(questId))
            {
                Debug.LogWarning($"Quest {questId} not found!");
                return false;
            }
            
            Quest quest = allQuests[questId];
            
            if (quest.state != Quest.QuestState.NotStarted)
            {
                Debug.Log($"Quest {questId} already started or completed");
                return false;
            }
            
            quest.state = Quest.QuestState.InProgress;
            activeQuests.Add(quest);
            
            Debug.Log($"Started quest: {quest.title}");
            return true;
        }
        
        public void UpdateQuestObjective(string objectiveId, int amount = 1)
        {
            foreach (var quest in activeQuests)
            {
                foreach (var objective in quest.objectives)
                {
                    if (objective.id == objectiveId)
                    {
                        objective.currentAmount += amount;
                        
                        // Check if objective complete
                        if (objective.currentAmount >= objective.requiredAmount)
                        {
                            CheckQuestCompletion(quest);
                        }
                        
                        return;
                    }
                }
            }
        }
        
        public void UpdateQuestObjectiveByType(Quest.Objective.ObjectiveType type, string targetId, int amount = 1)
        {
            foreach (var quest in activeQuests)
            {
                foreach (var objective in quest.objectives)
                {
                    if (objective.type == type && objective.targetId == targetId)
                    {
                        objective.currentAmount += amount;
                        
                        if (objective.currentAmount >= objective.requiredAmount)
                        {
                            CheckQuestCompletion(quest);
                        }
                    }
                }
            }
        }
        
        private void CheckQuestCompletion(Quest quest)
        {
            bool allComplete = true;
            
            foreach (var objective in quest.objectives)
            {
                if (objective.currentAmount < objective.requiredAmount)
                {
                    allComplete = false;
                    break;
                }
            }
            
            if (allComplete)
            {
                CompleteQuest(quest.id);
            }
        }
        
        public void CompleteQuest(string questId)
        {
            if (!allQuests.ContainsKey(questId)) return;
            
            Quest quest = allQuests[questId];
            
            if (quest.state != Quest.QuestState.InProgress) return;
            
            quest.state = Quest.QuestState.Completed;
            activeQuests.Remove(quest);
            completedQuests.Add(quest);
            
            // Give rewards
            GiveQuestRewards(quest.rewards);
            
            Debug.Log($"Completed quest: {quest.title}");
        }
        
        public void FailQuest(string questId)
        {
            if (!allQuests.ContainsKey(questId)) return;
            
            Quest quest = allQuests[questId];
            
            quest.state = Quest.QuestState.Failed;
            activeQuests.Remove(quest);
            failedQuests.Add(quest);
            
            Debug.Log($"Failed quest: {quest.title}");
        }
        
        private void GiveQuestRewards(Quest.QuestRewards rewards)
        {
            var gameManager = GameManager.Instance;
            
            if (gameManager != null)
            {
                gameManager.AddCredits(rewards.credits);
                gameManager.AddExperience(rewards.experience);
            }
            
            // Give items
            if (rewards.items != null)
            {
                foreach (var itemId in rewards.items)
                {
                    // Add to inventory
                    Debug.Log($"Received item: {itemId}");
                }
            }
        }
        
        #endregion
        
        #region Getters
        public List<Quest> GetActiveQuests() => activeQuests;
        public List<Quest> GetCompletedQuests() => completedQuests;
        
        public List<Quest> GetAvailableQuests()
        {
            List<Quest> available = new List<Quest>();
            
            foreach (var quest in allQuests.Values)
            {
                if (quest.state == Quest.QuestState.NotStarted)
                {
                    available.Add(quest);
                }
            }
            
            return available;
        }
        
        public Quest GetQuest(string questId)
        {
            return allQuests.ContainsKey(questId) ? allQuests[questId] : null;
        }
        
        #endregion
    }
}
