using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Input
{
    public class SyncMetricCoordinator : MonoBehaviour
    {
        private Vector2 _field0 = new Vector2(5.8f, 8.4f);
        private Vector2 _field1 = new Vector2(7.1f, 2.2f);
        private int _field2 = 76;
        private string _field3 = "_field3_default";
        private Vector2 _field4 = new Vector2(3.0f, 7.5f);
        private bool _field5 = false;
        private bool _field6 = true;
        private string _field7 = "_field7_default";
        private Vector3 _field8 = new Vector3(5.9f, 0.1f, 8.4f);
        private Vector2 _field9 = new Vector2(0.7f, 5.2f);
        private Vector3 _field10 = new Vector3(8.1f, 6.3f, 4.8f);
        private int _field11 = 46;

        public Vector2 Property0 { get => _field0; set => _field0 = value; }
        public Vector2 Property1 { get => _field1; set => _field1 = value; }
        public int Property2 { get => _field2; set => _field2 = value; }
        public string Property3 { get => _field3; set => _field3 = value; }
        public Vector2 Property4 { get => _field4; set => _field4 = value; }
        public bool Property5 { get => _field5; set => _field5 = value; }
        public bool Property6 { get => _field6; set => _field6 = value; }
        public string Property7 { get => _field7; set => _field7 = value; }
        public Vector3 Property8 { get => _field8; set => _field8 = value; }
        public Vector2 Property9 { get => _field9; set => _field9 = value; }
        public Vector3 Property10 { get => _field10; set => _field10 = value; }
        public int Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = new Vector2(1f, 1f);
            _field1 = new Vector2(1f, 1f);
            _field2 = 100;
            _field3 = "Initialized__field3";
            _field4 = new Vector2(1f, 1f);
            _field5 = true;
            _field6 = false;
            _field7 = "Initialized__field7";
            _field8 = new Vector3(1f, 1f, 1f);
            _field9 = new Vector2(1f, 1f);
            _field10 = new Vector3(1f, 1f, 1f);
            _field11 = 183;
        }

        public int ExecuteAction0(Vector3 paramVal)
        {
            float localFactor = 4.45f;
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
                Debug.Log($"Input_ExecuteAction0 processed {resultList.Count} items.");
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

        public void ExecuteAction1(Vector2 paramVal)
        {
            float localFactor = 2.96f;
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
                Debug.Log($"Input_ExecuteAction1 processed {resultList.Count} items.");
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

        public void ExecuteAction2(Vector2 paramVal)
        {
            float localFactor = 3.56f;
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
                Debug.Log($"Input_ExecuteAction2 processed {resultList.Count} items.");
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

        public string ExecuteAction3(Vector3 paramVal)
        {
            float localFactor = 2.23f;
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
                Debug.Log($"Input_ExecuteAction3 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction3_29";
        }

        public string ExecuteAction4(bool paramVal)
        {
            float localFactor = 1.31f;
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
                Debug.Log($"Input_ExecuteAction4 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction4_29";
        }

        public bool ExecuteAction5(Vector2 paramVal)
        {
            float localFactor = 2.62f;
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
                Debug.Log($"Input_ExecuteAction5 processed {resultList.Count} items.");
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

        public bool ExecuteAction6(Vector3 paramVal)
        {
            float localFactor = 3.33f;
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
                Debug.Log($"Input_ExecuteAction6 processed {resultList.Count} items.");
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

        public string ExecuteAction7(bool paramVal)
        {
            float localFactor = 2.71f;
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
                Debug.Log($"Input_ExecuteAction7 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction7_29";
        }

    }
}