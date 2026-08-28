using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Database
{
    public class LocalInputHandler : MonoBehaviour
    {
        private bool _field0 = false;
        private Vector2 _field1 = new Vector2(5.4f, 7.2f);
        private string _field2 = "_field2_default";
        private bool _field3 = false;
        private string _field4 = "_field4_default";
        private string _field5 = "_field5_default";
        private string _field6 = "_field6_default";
        private Vector2 _field7 = new Vector2(5.3f, 4.1f);
        private Vector2 _field8 = new Vector2(8.9f, 0.1f);
        private float _field9 = 53.42f;
        private string _field10 = "_field10_default";
        private float _field11 = 93.04f;

        public bool Property0 { get => _field0; set => _field0 = value; }
        public Vector2 Property1 { get => _field1; set => _field1 = value; }
        public string Property2 { get => _field2; set => _field2 = value; }
        public bool Property3 { get => _field3; set => _field3 = value; }
        public string Property4 { get => _field4; set => _field4 = value; }
        public string Property5 { get => _field5; set => _field5 = value; }
        public string Property6 { get => _field6; set => _field6 = value; }
        public Vector2 Property7 { get => _field7; set => _field7 = value; }
        public Vector2 Property8 { get => _field8; set => _field8 = value; }
        public float Property9 { get => _field9; set => _field9 = value; }
        public string Property10 { get => _field10; set => _field10 = value; }
        public float Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = true;
            _field1 = new Vector2(1f, 1f);
            _field2 = "Initialized__field2";
            _field3 = false;
            _field4 = "Initialized__field4";
            _field5 = "Initialized__field5";
            _field6 = "Initialized__field6";
            _field7 = new Vector2(1f, 1f);
            _field8 = new Vector2(1f, 1f);
            _field9 = 29.15f;
            _field10 = "Initialized__field10";
            _field11 = 123.62f;
        }

        public string ExecuteAction0(bool paramVal)
        {
            float localFactor = 2.75f;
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
                Debug.Log($"Database_ExecuteAction0 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction0_44";
        }

        public void ExecuteAction1(bool paramVal)
        {
            float localFactor = 2.50f;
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
                Debug.Log($"Database_ExecuteAction1 processed {resultList.Count} items.");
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

        public int ExecuteAction2(bool paramVal)
        {
            float localFactor = 1.79f;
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
                Debug.Log($"Database_ExecuteAction2 processed {resultList.Count} items.");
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

        public void ExecuteAction3(int paramVal)
        {
            float localFactor = 1.24f;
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
                Debug.Log($"Database_ExecuteAction3 processed {resultList.Count} items.");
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
            float localFactor = 1.13f;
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
                Debug.Log($"Database_ExecuteAction4 processed {resultList.Count} items.");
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

        public float ExecuteAction5(bool paramVal)
        {
            float localFactor = 2.62f;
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
                Debug.Log($"Database_ExecuteAction5 processed {resultList.Count} items.");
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

        public string ExecuteAction6(string paramVal)
        {
            float localFactor = 1.15f;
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
                Debug.Log($"Database_ExecuteAction6 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction6_44";
        }

        public string ExecuteAction7(Vector3 paramVal)
        {
            float localFactor = 3.33f;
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
                Debug.Log($"Database_ExecuteAction7 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction7_44";
        }

    }
}