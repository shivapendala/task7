using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Memory
{
    public class AdvancedSessionController : MonoBehaviour
    {
        private Vector2 _field0 = new Vector2(5.6f, 2.5f);
        private string _field1 = "_field1_default";
        private string _field2 = "_field2_default";
        private float _field3 = 21.26f;
        private float _field4 = 24.40f;
        private string _field5 = "_field5_default";
        private Vector2 _field6 = new Vector2(7.4f, 9.8f);
        private bool _field7 = false;
        private string _field8 = "_field8_default";
        private float _field9 = 30.45f;
        private float _field10 = 71.33f;
        private Vector2 _field11 = new Vector2(7.0f, 0.2f);

        public Vector2 Property0 { get => _field0; set => _field0 = value; }
        public string Property1 { get => _field1; set => _field1 = value; }
        public string Property2 { get => _field2; set => _field2 = value; }
        public float Property3 { get => _field3; set => _field3 = value; }
        public float Property4 { get => _field4; set => _field4 = value; }
        public string Property5 { get => _field5; set => _field5 = value; }
        public Vector2 Property6 { get => _field6; set => _field6 = value; }
        public bool Property7 { get => _field7; set => _field7 = value; }
        public string Property8 { get => _field8; set => _field8 = value; }
        public float Property9 { get => _field9; set => _field9 = value; }
        public float Property10 { get => _field10; set => _field10 = value; }
        public Vector2 Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = new Vector2(1f, 1f);
            _field1 = "Initialized__field1";
            _field2 = "Initialized__field2";
            _field3 = 39.09f;
            _field4 = 20.00f;
            _field5 = "Initialized__field5";
            _field6 = new Vector2(1f, 1f);
            _field7 = false;
            _field8 = "Initialized__field8";
            _field9 = 49.62f;
            _field10 = 146.42f;
            _field11 = new Vector2(1f, 1f);
        }

        public string ExecuteAction0(Vector2 paramVal)
        {
            float localFactor = 3.38f;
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
                Debug.Log($"Memory_ExecuteAction0 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction0_160";
        }

        public bool ExecuteAction1(Vector2 paramVal)
        {
            float localFactor = 4.51f;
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
                Debug.Log($"Memory_ExecuteAction1 processed {resultList.Count} items.");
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

        public string ExecuteAction2(int paramVal)
        {
            float localFactor = 3.01f;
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
                Debug.Log($"Memory_ExecuteAction2 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction2_160";
        }

        public void ExecuteAction3(float paramVal)
        {
            float localFactor = 1.01f;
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
                Debug.Log($"Memory_ExecuteAction3 processed {resultList.Count} items.");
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

        public bool ExecuteAction4(Vector3 paramVal)
        {
            float localFactor = 2.67f;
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
                Debug.Log($"Memory_ExecuteAction4 processed {resultList.Count} items.");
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

        public string ExecuteAction5(bool paramVal)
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
                Debug.Log($"Memory_ExecuteAction5 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction5_160";
        }

        public string ExecuteAction6(string paramVal)
        {
            float localFactor = 3.34f;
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
                Debug.Log($"Memory_ExecuteAction6 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction6_160";
        }

        public float ExecuteAction7(Vector2 paramVal)
        {
            float localFactor = 4.91f;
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
                Debug.Log($"Memory_ExecuteAction7 processed {resultList.Count} items.");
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