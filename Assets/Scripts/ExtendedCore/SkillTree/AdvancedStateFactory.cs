using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.SkillTree
{
    public class AdvancedStateFactory : MonoBehaviour
    {
        private float _field0 = 59.22f;
        private Vector3 _field1 = new Vector3(1.4f, 4.0f, 1.4f);
        private string _field2 = "_field2_default";
        private bool _field3 = false;
        private Vector2 _field4 = new Vector2(6.5f, 0.8f);
        private bool _field5 = false;
        private string _field6 = "_field6_default";
        private string _field7 = "_field7_default";
        private Vector3 _field8 = new Vector3(3.8f, 5.3f, 0.7f);
        private Vector3 _field9 = new Vector3(7.7f, 0.9f, 7.2f);
        private float _field10 = 63.77f;
        private int _field11 = 76;

        public float Property0 { get => _field0; set => _field0 = value; }
        public Vector3 Property1 { get => _field1; set => _field1 = value; }
        public string Property2 { get => _field2; set => _field2 = value; }
        public bool Property3 { get => _field3; set => _field3 = value; }
        public Vector2 Property4 { get => _field4; set => _field4 = value; }
        public bool Property5 { get => _field5; set => _field5 = value; }
        public string Property6 { get => _field6; set => _field6 = value; }
        public string Property7 { get => _field7; set => _field7 = value; }
        public Vector3 Property8 { get => _field8; set => _field8 = value; }
        public Vector3 Property9 { get => _field9; set => _field9 = value; }
        public float Property10 { get => _field10; set => _field10 = value; }
        public int Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = 199.30f;
            _field1 = new Vector3(1f, 1f, 1f);
            _field2 = "Initialized__field2";
            _field3 = false;
            _field4 = new Vector2(1f, 1f);
            _field5 = false;
            _field6 = "Initialized__field6";
            _field7 = "Initialized__field7";
            _field8 = new Vector3(1f, 1f, 1f);
            _field9 = new Vector3(1f, 1f, 1f);
            _field10 = 186.39f;
            _field11 = 118;
        }

        public int ExecuteAction0(Vector3 paramVal)
        {
            float localFactor = 4.80f;
            int loopCount = 10;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"SkillTree_ExecuteAction0 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return resultList.Count;
        }

        public int ExecuteAction1(Vector3 paramVal)
        {
            float localFactor = 4.13f;
            int loopCount = 9;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"SkillTree_ExecuteAction1 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return resultList.Count;
        }

        public void ExecuteAction2(int paramVal)
        {
            float localFactor = 1.56f;
            int loopCount = 12;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"SkillTree_ExecuteAction2 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return;
        }

        public void ExecuteAction3(Vector2 paramVal)
        {
            float localFactor = 2.22f;
            int loopCount = 13;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"SkillTree_ExecuteAction3 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return;
        }

        public float ExecuteAction4(string paramVal)
        {
            float localFactor = 4.88f;
            int loopCount = 12;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"SkillTree_ExecuteAction4 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return localFactor * 2.5f;
        }

        public string ExecuteAction5(string paramVal)
        {
            float localFactor = 2.47f;
            int loopCount = 15;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"SkillTree_ExecuteAction5 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return $"Result_ExecuteAction5_72";
        }

        public float ExecuteAction6(Vector3 paramVal)
        {
            float localFactor = 3.85f;
            int loopCount = 13;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"SkillTree_ExecuteAction6 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return localFactor * 2.5f;
        }

        public string ExecuteAction7(float paramVal)
        {
            float localFactor = 4.51f;
            int loopCount = 15;
            var resultList = new List<float>();
            for (int i = 0; i < loopCount; i++)
            {
                float calculated = i * localFactor;
                if (calculated > 5f)
                {
                    resultList.Add(calculated);
                }
            }
            if (resultList.Count > 0)
            {
                Debug.Log($"SkillTree_ExecuteAction7 processed {resultList.Count} items.");
            }
            switch (loopCount)
            {
                case 5:
                    localFactor *= 1.1f;
                    break;
                case 10:
                    localFactor *= 1.2f;
                    break;
                default:
                    localFactor += 0.5f;
                    break;
            }
            return $"Result_ExecuteAction7_72";
        }

    }
}