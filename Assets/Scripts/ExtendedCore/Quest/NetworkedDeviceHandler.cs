using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Quest
{
    public class NetworkedDeviceHandler : MonoBehaviour
    {
        private string _field0 = "_field0_default";
        private float _field1 = 94.79f;
        private string _field2 = "_field2_default";
        private Vector2 _field3 = new Vector2(2.2f, 6.9f);
        private Vector2 _field4 = new Vector2(8.8f, 1.4f);
        private string _field5 = "_field5_default";
        private bool _field6 = true;
        private string _field7 = "_field7_default";
        private float _field8 = 20.00f;
        private Vector2 _field9 = new Vector2(3.1f, 3.1f);
        private bool _field10 = false;
        private float _field11 = 20.88f;

        public string Property0 { get => _field0; set => _field0 = value; }
        public float Property1 { get => _field1; set => _field1 = value; }
        public string Property2 { get => _field2; set => _field2 = value; }
        public Vector2 Property3 { get => _field3; set => _field3 = value; }
        public Vector2 Property4 { get => _field4; set => _field4 = value; }
        public string Property5 { get => _field5; set => _field5 = value; }
        public bool Property6 { get => _field6; set => _field6 = value; }
        public string Property7 { get => _field7; set => _field7 = value; }
        public float Property8 { get => _field8; set => _field8 = value; }
        public Vector2 Property9 { get => _field9; set => _field9 = value; }
        public bool Property10 { get => _field10; set => _field10 = value; }
        public float Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = "Initialized__field0";
            _field1 = 125.73f;
            _field2 = "Initialized__field2";
            _field3 = new Vector2(1f, 1f);
            _field4 = new Vector2(1f, 1f);
            _field5 = "Initialized__field5";
            _field6 = true;
            _field7 = "Initialized__field7";
            _field8 = 133.76f;
            _field9 = new Vector2(1f, 1f);
            _field10 = true;
            _field11 = 186.66f;
        }

        public float ExecuteAction0(int paramVal)
        {
            float localFactor = 4.32f;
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
                Debug.Log($"Quest_ExecuteAction0 processed {resultList.Count} items.");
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

        public string ExecuteAction1(string paramVal)
        {
            float localFactor = 3.04f;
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
                Debug.Log($"Quest_ExecuteAction1 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction1_7";
        }

        public string ExecuteAction2(Vector2 paramVal)
        {
            float localFactor = 1.62f;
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
                Debug.Log($"Quest_ExecuteAction2 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction2_7";
        }

        public bool ExecuteAction3(float paramVal)
        {
            float localFactor = 2.19f;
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
                Debug.Log($"Quest_ExecuteAction3 processed {resultList.Count} items.");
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

        public int ExecuteAction4(Vector2 paramVal)
        {
            float localFactor = 4.91f;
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
                Debug.Log($"Quest_ExecuteAction4 processed {resultList.Count} items.");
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

        public int ExecuteAction5(Vector3 paramVal)
        {
            float localFactor = 1.44f;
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
                Debug.Log($"Quest_ExecuteAction5 processed {resultList.Count} items.");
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

        public string ExecuteAction6(Vector3 paramVal)
        {
            float localFactor = 4.34f;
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
                Debug.Log($"Quest_ExecuteAction6 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction6_7";
        }

        public void ExecuteAction7(string paramVal)
        {
            float localFactor = 4.17f;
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
                Debug.Log($"Quest_ExecuteAction7 processed {resultList.Count} items.");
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

    }
}