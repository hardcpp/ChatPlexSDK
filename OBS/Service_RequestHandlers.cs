using System;
using System.Collections.Generic;
using System.Linq;
using CP_SDK.OBS.Models;
using CP_SDK.Pool;
using Newtonsoft.Json.Linq;

namespace CP_SDK.OBS
{
    /// <summary>
    /// Service request handlers
    /// </summary>
    public partial class Service
    {
        /// <summary>
        /// GetRecordingStatus request callback
        /// </summary>
        /// <param name="p_RequestID">Request ID</param>
        /// <param name="p_Result">Is successfull</param>
        /// <param name="p_JObject">Reply</param>
        private static void HandleRequest_GetRecordStatus(string p_RequestID, bool p_Result, JObject p_JObject)
        {
            if (!p_Result)
                return;

            bool l_IsRecording = p_JObject["outputActive"]?.Value<bool>() ?? false;
            if (l_IsRecording != IsRecording)
            {
                IsRecording = l_IsRecording;
                OnRecordingStatusChanged?.Invoke(IsRecording);
            }
        }


        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// GetGroupSceneItemList request callback
        /// </summary>
        /// <param name="p_RequestID">Request ID</param>
        /// <param name="p_Result">Is successfull</param>
        /// <param name="p_JObject">Reply</param>
        private static void HandleRequest_GetSourceFilterList(string p_RequestID, bool p_Result, JObject p_JObject)
        {
            if (!p_Result || !p_RequestID.StartsWith("Scene_") || !p_RequestID.Contains('|') ||
                !p_RequestID.Contains("Filters_"))
                return;

            string[] l_IDParts    = p_RequestID.Split('|');
            string   l_SceneUUID  = l_IDParts[0].Substring("Scene_".Length);
            string   l_SourceUUID = l_IDParts[1].Substring("Filters_".Length);

            if (!Scenes.TryGetValue(l_SceneUUID, out Scene l_Scene))
                return;

            SceneItem l_Source = l_Scene.sceneItems.FirstOrDefault(x => x.sourceUuid == l_SourceUUID);
            if (l_Source == null)
            {
                SceneItem l_Group = l_Scene.sceneItems
                    .Where(x => x.SubItems != null && x.SubItems.Count() > 0 &&
                                x.SubItems.Any(y => y.sourceUuid == l_SourceUUID)).FirstOrDefault();
                if (l_Group != null)
                    l_Source = l_Group.SubItems.FirstOrDefault(x => x.sourceUuid == l_SourceUUID);
            }

            if (l_Source == null)
                return;

            var l_SubItemsJArray = p_JObject["filters"] as JArray;
            l_Source.DeserializeFilters(l_SubItemsJArray);
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// GetSceneItemList request callback
        /// </summary>
        /// <param name="p_RequestID">Request ID</param>
        /// <param name="p_Result">Is successfull</param>
        /// <param name="p_JObject">Reply</param>
        private static void HandleRequest_GetSceneItemList(string p_RequestID, bool p_Result, JObject p_JObject)
        {
            if (!p_Result || !p_RequestID.StartsWith("Scene_"))
                return;

            string l_SceneUUID = p_RequestID.Substring("Scene_".Length);
            DeserializeScene(l_SceneUUID, p_JObject, false);
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// GetGroupSceneItemList request callback
        /// </summary>
        /// <param name="p_RequestID">Request ID</param>
        /// <param name="p_Result">Is successfull</param>
        /// <param name="p_JObject">Reply</param>
        private static void HandleRequest_GetGroupSceneItemList(string p_RequestID, bool p_Result, JObject p_JObject)
        {
            if (!p_Result || !p_RequestID.StartsWith("Scene_") || !p_RequestID.Contains('|') ||
                !p_RequestID.Contains("Group_"))
                return;

            string[] l_IDParts   = p_RequestID.Split('|');
            string   l_SceneUUID = l_IDParts[0].Substring("Scene_".Length);
            string   l_GroupUUID = l_IDParts[1].Substring("Group_".Length);

            if (!Scenes.TryGetValue(l_SceneUUID, out Scene l_Scene))
                return;

            SceneItem l_Group = l_Scene.sceneItems.FirstOrDefault(x => x.sourceUuid == l_GroupUUID);
            if (l_Group == null)
                return;

            var l_SubItemsJArray = p_JObject["sceneItems"] as JArray;
            l_Group.DeserializeSubItems(l_SubItemsJArray);
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// GetSceneList request callback
        /// </summary>
        /// <param name="p_RequestID">Request ID</param>
        /// <param name="p_Result">Is successfull</param>
        /// <param name="p_JObject">Reply</param>
        private static void HandleRequest_GetSceneList(string p_RequestID, bool p_Result, JObject p_JObject)
        {
            if (!p_Result)
                return;

            string l_CurrentPreviewSceneUuid = p_JObject["currentPreviewSceneUuid"]?.Value<string>() ?? "";
            string l_CurrentProgramSceneUuid = p_JObject["currentProgramSceneUuid"]?.Value<string>() ?? "";

            var          l_JsonScenes     = p_JObject["scenes"] as JArray;
            List<string> l_ExistingScenes = MTListPool<string>.Get();
            try
            {
                l_ExistingScenes.Clear();

                for (int l_I = 0; l_I < l_JsonScenes.Count; ++l_I)
                {
                    string l_SceneUUID = l_JsonScenes[l_I]["sceneUuid"].Value<string>();
                    DeserializeScene(l_SceneUUID, l_JsonScenes[l_I] as JObject);
                    l_ExistingScenes.Add(l_SceneUUID);
                }

                Scene[] l_CurrentSceneList = Scenes.Values.ToArray();
                for (int l_I = 0; l_I < l_CurrentSceneList.Length; ++l_I)
                {
                    if (l_ExistingScenes.Contains(l_CurrentSceneList[l_I].sceneUuid))
                        continue;

                    Scene l_SceneToRemove = l_CurrentSceneList[l_I];
                    if (Scenes.TryRemove(l_CurrentSceneList[l_I].sceneUuid, out _))
                    {
                        ChatPlexSDK.Logger.Debug("[CP_SDK.OBS][Service.HandleRequest_GetSceneList] Scene \"" +
                                                 l_SceneToRemove.sceneName + "\" was destroyed!");
                        Scene.Release(l_SceneToRemove);
                    }
                }
            }
            catch (Exception l_Exception)
            {
                ChatPlexSDK.Logger.Error("[CP_SDK.OBS][Service.HandleRequest_GetSceneList] Error:");
                ChatPlexSDK.Logger.Error(l_Exception);
            }
            finally
            {
                l_ExistingScenes.Clear();
                MTListPool<string>.Release(l_ExistingScenes);
            }

            if (p_RequestID == "FinalGetSceneList")
            {
                OnSceneListRefreshed?.Invoke();

                if ((ActiveProgramScene == null || ActiveProgramScene.sceneUuid != l_CurrentProgramSceneUuid) &&
                    Scenes.TryGetValue(l_CurrentProgramSceneUuid, out Scene l_Scene))
                {
                    Scene l_OldScene = ActiveProgramScene;
                    ActiveProgramScene = l_Scene;
                    OnActiveProgramSceneChanged?.Invoke(l_OldScene, l_Scene);
                }

                if ((ActivePreviewScene == null || ActivePreviewScene.sceneUuid != l_CurrentPreviewSceneUuid) &&
                    Scenes.TryGetValue(l_CurrentPreviewSceneUuid, out l_Scene))
                {
                    Scene l_OldScene = ActivePreviewScene;
                    ActivePreviewScene = l_Scene;

                    OnActivePreviewSceneChanged?.Invoke(l_OldScene, l_Scene);
                }
            }
            else if (p_RequestID == "FirstGetSceneList")
            {
                var l_Queries = new List<(string Type, string ID, JObject Data)>();
                foreach (KeyValuePair<string, Scene> l_KVP in Scenes)
                    l_Queries.Add(("GetSceneItemList", $"Scene_{l_KVP.Value.sceneUuid}",
                                   new JObject { ["sceneUuid"] = l_KVP.Value.sceneUuid }));

                l_Queries.Add(("GetSceneList", "FinalGetSceneList", null));
                l_Queries.Add(("GetSceneTransitionList", null, null));
                l_Queries.Add(("GetStreamStatus", null, null));
                l_Queries.Add(("GetRecordStatus", null, null));

                SendRequestBatch("InitialQueries", l_Queries);
            }
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// GetSceneTransitionList request callback
        /// </summary>
        /// <param name="p_RequestID">Request ID</param>
        /// <param name="p_Result">Is successfull</param>
        /// <param name="p_JObject">Reply</param>
        private static void HandleRequest_GetSceneTransitionList(string p_RequestID, bool p_Result, JObject p_JObject)
        {
            if (!p_Result)
                return;

            string l_CurrentSceneTransitionUuid = p_JObject["currentSceneTransitionUuid"]?.Value<string>() ?? "";

            var          l_JsonTransitions     = p_JObject["transitions"] as JArray;
            List<string> l_ExistingTransitions = MTListPool<string>.Get();
            try
            {
                l_ExistingTransitions.Clear();

                for (int l_I = 0; l_I < l_JsonTransitions.Count; ++l_I)
                {
                    string l_TransitionUUID = l_JsonTransitions[l_I]["transitionUuid"].Value<string>();
                    DeserializeTransition(l_TransitionUUID, l_JsonTransitions[l_I] as JObject);
                    l_ExistingTransitions.Add(l_TransitionUUID);
                }

                Transition[] l_CurrentTransitionList = Transitions.Values.ToArray();
                for (int l_I = 0; l_I < l_CurrentTransitionList.Length; ++l_I)
                {
                    if (l_ExistingTransitions.Contains(l_CurrentTransitionList[l_I].transitionUuid))
                        continue;

                    Transition l_TransitionToRemove = l_CurrentTransitionList[l_I];
                    if (Transitions.TryRemove(l_CurrentTransitionList[l_I].transitionUuid, out _))
                    {
                        ChatPlexSDK.Logger.Debug(
                            "[CP_SDK.OBS][Service.HandleRequest_GetSceneTransitionList] Transition \"" +
                            l_TransitionToRemove.transitionName + "\" was destroyed!");
                        Transition.Release(l_TransitionToRemove);
                    }
                }
            }
            catch (Exception l_Exception)
            {
                ChatPlexSDK.Logger.Error("[CP_SDK.OBS][Service.HandleRequest_GetSceneTransitionList] Error:");
                ChatPlexSDK.Logger.Error(l_Exception);
            }
            finally
            {
                l_ExistingTransitions.Clear();
                MTListPool<string>.Release(l_ExistingTransitions);
            }

            OnTransitionListRefreshed?.Invoke();

            if ((ActiveTransition == null || ActiveTransition.transitionUuid != l_CurrentSceneTransitionUuid) &&
                Transitions.TryGetValue(l_CurrentSceneTransitionUuid, out Transition l_Transition))
            {
                Transition l_OldTransition = ActiveTransition;
                ActiveTransition = l_Transition;

                OnActiveTransitionChanged?.Invoke(l_OldTransition, l_Transition);
            }
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// GetStreamStatus request callback
        /// </summary>
        /// <param name="p_RequestID">Request ID</param>
        /// <param name="p_Result">Is successfull</param>
        /// <param name="p_JObject">Reply</param>
        private static void HandleRequest_GetStreamStatus(string p_RequestID, bool p_Result, JObject p_JObject)
        {
            if (!p_Result)
                return;

            bool l_IsStreaming = p_JObject["outputActive"]?.Value<bool>() ?? false;
            if (l_IsStreaming != IsStreaming)
            {
                IsStreaming = l_IsStreaming;
                OnStreamingStatusChanged?.Invoke(IsStreaming);
            }
        }
    }
}
