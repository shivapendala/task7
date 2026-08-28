using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.SkillTree
{
    public class InternalTriggerValidator : MonoBehaviour
    {
        private float _field0 = 52.14f;
        private Vector3 _field1 = new Vector3(7.3f, 1.9f, 3.8f);
        private Vector3 _field2 = new Vector3(6.4f, 0.7f, 4.3f);
        private Vector3 _field3 = new Vector3(1.4f, 1.9f, 2.5f);
        private Vector2 _field4 = new Vector2(7.4f, 3.9f);
        private Vector2 _field5 = new Vector2(6.3f, 5.8f);
        private string _field6 = "_field6_default";
        private float _field7 = 14.44f;
        private float _field8 = 3.54f;
        private int _field9 = 88;
        private bool _field10 = true;
        private string _field11 = "_field11_default";

        public float Property0 { get => _field0; set => _field0 = value; }
        public Vector3 Property1 { get => _field1; set => _field1 = value; }
        public Vector3 Property2 { get => _field2; set => _field2 = value; }
        public Vector3 Property3 { get => _field3; set => _field3 = value; }
        public Vector2 Property4 { get => _field4; set => _field4 = value; }
        public Vector2 Property5 { get => _field5; set => _field5 = value; }
        public string Property6 { get => _field6; set => _field6 = value; }
        public float Property7 { get => _field7; set => _field7 = value; }
        public float Property8 { get => _field8; set => _field8 = value; }
        public int Property9 { get => _field9; set => _field9 = value; }
        public bool Property10 { get => _field10; set => _field10 = value; }
        public string Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = 66.93f;
            _field1 = new Vector3(1f, 1f, 1f);
            _field2 = new Vector3(1f, 1f, 1f);
            _field3 = new Vector3(1f, 1f, 1f);
            _field4 = new Vector2(1f, 1f);
            _field5 = new Vector2(1f, 1f);
            _field6 = "Initialized__field6";
            _field7 = 56.03f;
            _field8 = 26.46f;
            _field9 = 155;
            _field10 = true;
            _field11 = "Initialized__field11";
        }

        public string ExecuteAction0(float paramVal)
        {
            float localFactor = 1.12f;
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
            return $"Result_ExecuteAction0_14";
        }

        public string ExecuteAction1(bool paramVal)
        {
            float localFactor = 4.18f;
            int loopCount = 5;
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
            return $"Result_ExecuteAction1_14";
        }

        public int ExecuteAction2(int paramVal)
        {
            float localFactor = 2.92f;
            int loopCount = 11;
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
            return resultList.Count;
        }

        public void ExecuteAction3(Vector3 paramVal)
        {
            float localFactor = 2.16f;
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

        public int ExecuteAction4(string paramVal)
        {
            float localFactor = 4.32f;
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
            return resultList.Count;
        }

        public void ExecuteAction5(int paramVal)
        {
            float localFactor = 4.12f;
            int loopCount = 11;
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
            return;
        }

        public int ExecuteAction6(Vector2 paramVal)
        {
            float localFactor = 3.08f;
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
            return resultList.Count;
        }

        public float ExecuteAction7(Vector3 paramVal)
        {
            float localFactor = 4.06f;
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
            return localFactor * 2.5f;
        }

    }
}