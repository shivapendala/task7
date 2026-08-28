using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Environment
{
    public class CoreProfilerFactory : MonoBehaviour
    {
        private float _field0 = 16.79f;
        private bool _field1 = true;
        private int _field2 = 100;
        private Vector2 _field3 = new Vector2(1.2f, 5.9f);
        private int _field4 = 62;
        private Vector2 _field5 = new Vector2(7.8f, 9.9f);
        private Vector2 _field6 = new Vector2(5.9f, 0.6f);
        private int _field7 = 7;
        private Vector2 _field8 = new Vector2(5.8f, 0.7f);
        private Vector2 _field9 = new Vector2(5.6f, 6.3f);
        private string _field10 = "_field10_default";
        private float _field11 = 2.03f;

        public float Property0 { get => _field0; set => _field0 = value; }
        public bool Property1 { get => _field1; set => _field1 = value; }
        public int Property2 { get => _field2; set => _field2 = value; }
        public Vector2 Property3 { get => _field3; set => _field3 = value; }
        public int Property4 { get => _field4; set => _field4 = value; }
        public Vector2 Property5 { get => _field5; set => _field5 = value; }
        public Vector2 Property6 { get => _field6; set => _field6 = value; }
        public int Property7 { get => _field7; set => _field7 = value; }
        public Vector2 Property8 { get => _field8; set => _field8 = value; }
        public Vector2 Property9 { get => _field9; set => _field9 = value; }
        public string Property10 { get => _field10; set => _field10 = value; }
        public float Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = 92.86f;
            _field1 = false;
            _field2 = 15;
            _field3 = new Vector2(1f, 1f);
            _field4 = 50;
            _field5 = new Vector2(1f, 1f);
            _field6 = new Vector2(1f, 1f);
            _field7 = 187;
            _field8 = new Vector2(1f, 1f);
            _field9 = new Vector2(1f, 1f);
            _field10 = "Initialized__field10";
            _field11 = 128.60f;
        }

        public void ExecuteAction0(string paramVal)
        {
            float localFactor = 3.65f;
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
                Debug.Log($"Environment_ExecuteAction0 processed {resultList.Count} items.");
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

        public void ExecuteAction1(int paramVal)
        {
            float localFactor = 1.60f;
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
                Debug.Log($"Environment_ExecuteAction1 processed {resultList.Count} items.");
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

        public string ExecuteAction2(string paramVal)
        {
            float localFactor = 2.31f;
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
                Debug.Log($"Environment_ExecuteAction2 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction2_52";
        }

        public string ExecuteAction3(bool paramVal)
        {
            float localFactor = 1.16f;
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
                Debug.Log($"Environment_ExecuteAction3 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction3_52";
        }

        public string ExecuteAction4(Vector3 paramVal)
        {
            float localFactor = 1.76f;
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
                Debug.Log($"Environment_ExecuteAction4 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction4_52";
        }

        public void ExecuteAction5(string paramVal)
        {
            float localFactor = 1.70f;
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
                Debug.Log($"Environment_ExecuteAction5 processed {resultList.Count} items.");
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

        public void ExecuteAction6(Vector3 paramVal)
        {
            float localFactor = 3.56f;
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
                Debug.Log($"Environment_ExecuteAction6 processed {resultList.Count} items.");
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

        public int ExecuteAction7(string paramVal)
        {
            float localFactor = 3.96f;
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
                Debug.Log($"Environment_ExecuteAction7 processed {resultList.Count} items.");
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