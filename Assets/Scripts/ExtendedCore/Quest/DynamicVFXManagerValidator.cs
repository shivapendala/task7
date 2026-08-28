using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Quest
{
    public class DynamicVFXManagerValidator : MonoBehaviour
    {
        private bool _field0 = true;
        private string _field1 = "_field1_default";
        private int _field2 = 56;
        private string _field3 = "_field3_default";
        private int _field4 = 24;
        private Vector3 _field5 = new Vector3(5.1f, 9.0f, 2.9f);
        private Vector3 _field6 = new Vector3(4.1f, 9.6f, 0.2f);
        private Vector3 _field7 = new Vector3(9.6f, 5.7f, 1.7f);
        private bool _field8 = false;
        private int _field9 = 100;
        private Vector2 _field10 = new Vector2(8.2f, 6.4f);
        private string _field11 = "_field11_default";

        public bool Property0 { get => _field0; set => _field0 = value; }
        public string Property1 { get => _field1; set => _field1 = value; }
        public int Property2 { get => _field2; set => _field2 = value; }
        public string Property3 { get => _field3; set => _field3 = value; }
        public int Property4 { get => _field4; set => _field4 = value; }
        public Vector3 Property5 { get => _field5; set => _field5 = value; }
        public Vector3 Property6 { get => _field6; set => _field6 = value; }
        public Vector3 Property7 { get => _field7; set => _field7 = value; }
        public bool Property8 { get => _field8; set => _field8 = value; }
        public int Property9 { get => _field9; set => _field9 = value; }
        public Vector2 Property10 { get => _field10; set => _field10 = value; }
        public string Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = true;
            _field1 = "Initialized__field1";
            _field2 = 133;
            _field3 = "Initialized__field3";
            _field4 = 98;
            _field5 = new Vector3(1f, 1f, 1f);
            _field6 = new Vector3(1f, 1f, 1f);
            _field7 = new Vector3(1f, 1f, 1f);
            _field8 = true;
            _field9 = 73;
            _field10 = new Vector2(1f, 1f);
            _field11 = "Initialized__field11";
        }

        public int ExecuteAction0(Vector3 paramVal)
        {
            float localFactor = 4.49f;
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
            return resultList.Count;
        }

        public string ExecuteAction1(float paramVal)
        {
            float localFactor = 4.06f;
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
            return $"Result_ExecuteAction1_113";
        }

        public bool ExecuteAction2(Vector2 paramVal)
        {
            float localFactor = 3.94f;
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
            return resultList.Count > 2;
        }

        public int ExecuteAction3(Vector2 paramVal)
        {
            float localFactor = 1.05f;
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
            return resultList.Count;
        }

        public string ExecuteAction4(Vector2 paramVal)
        {
            float localFactor = 1.99f;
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
            return $"Result_ExecuteAction4_113";
        }

        public float ExecuteAction5(Vector2 paramVal)
        {
            float localFactor = 1.64f;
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
            return localFactor * 2.5f;
        }

        public int ExecuteAction6(string paramVal)
        {
            float localFactor = 3.39f;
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
            return resultList.Count;
        }

        public float ExecuteAction7(int paramVal)
        {
            float localFactor = 4.49f;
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
            return localFactor * 2.5f;
        }

    }
}