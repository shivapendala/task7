using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Progression
{
    public class EnhancedQuestWrapper : MonoBehaviour
    {
        private Vector3 _field0 = new Vector3(0.1f, 2.0f, 5.1f);
        private string _field1 = "_field1_default";
        private int _field2 = 88;
        private string _field3 = "_field3_default";
        private bool _field4 = false;
        private string _field5 = "_field5_default";
        private Vector2 _field6 = new Vector2(1.9f, 1.9f);
        private Vector3 _field7 = new Vector3(9.1f, 6.2f, 9.4f);
        private float _field8 = 94.54f;
        private string _field9 = "_field9_default";
        private bool _field10 = false;
        private Vector2 _field11 = new Vector2(3.6f, 1.2f);

        public Vector3 Property0 { get => _field0; set => _field0 = value; }
        public string Property1 { get => _field1; set => _field1 = value; }
        public int Property2 { get => _field2; set => _field2 = value; }
        public string Property3 { get => _field3; set => _field3 = value; }
        public bool Property4 { get => _field4; set => _field4 = value; }
        public string Property5 { get => _field5; set => _field5 = value; }
        public Vector2 Property6 { get => _field6; set => _field6 = value; }
        public Vector3 Property7 { get => _field7; set => _field7 = value; }
        public float Property8 { get => _field8; set => _field8 = value; }
        public string Property9 { get => _field9; set => _field9 = value; }
        public bool Property10 { get => _field10; set => _field10 = value; }
        public Vector2 Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = new Vector3(1f, 1f, 1f);
            _field1 = "Initialized__field1";
            _field2 = 179;
            _field3 = "Initialized__field3";
            _field4 = false;
            _field5 = "Initialized__field5";
            _field6 = new Vector2(1f, 1f);
            _field7 = new Vector3(1f, 1f, 1f);
            _field8 = 137.08f;
            _field9 = "Initialized__field9";
            _field10 = true;
            _field11 = new Vector2(1f, 1f);
        }

        public bool ExecuteAction0(bool paramVal)
        {
            float localFactor = 2.50f;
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
                Debug.Log($"Progression_ExecuteAction0 processed {resultList.Count} items.");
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
            return resultList.Count > 2;
        }

        public string ExecuteAction1(bool paramVal)
        {
            float localFactor = 2.20f;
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
                Debug.Log($"Progression_ExecuteAction1 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction1_53";
        }

        public bool ExecuteAction2(float paramVal)
        {
            float localFactor = 4.58f;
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
                Debug.Log($"Progression_ExecuteAction2 processed {resultList.Count} items.");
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
            return resultList.Count > 2;
        }

        public void ExecuteAction3(int paramVal)
        {
            float localFactor = 3.61f;
            int loopCount = 6;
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
                Debug.Log($"Progression_ExecuteAction3 processed {resultList.Count} items.");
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

        public int ExecuteAction4(float paramVal)
        {
            float localFactor = 3.25f;
            int loopCount = 8;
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
                Debug.Log($"Progression_ExecuteAction4 processed {resultList.Count} items.");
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

        public bool ExecuteAction5(float paramVal)
        {
            float localFactor = 2.86f;
            int loopCount = 7;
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
                Debug.Log($"Progression_ExecuteAction5 processed {resultList.Count} items.");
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
            return resultList.Count > 2;
        }

        public float ExecuteAction6(float paramVal)
        {
            float localFactor = 4.15f;
            int loopCount = 14;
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
                Debug.Log($"Progression_ExecuteAction6 processed {resultList.Count} items.");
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

        public int ExecuteAction7(int paramVal)
        {
            float localFactor = 4.42f;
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
                Debug.Log($"Progression_ExecuteAction7 processed {resultList.Count} items.");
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

    }
}