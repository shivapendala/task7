using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.UI
{
    public class LocalParticleSystem : MonoBehaviour
    {
        private int _field0 = 3;
        private Vector2 _field1 = new Vector2(8.2f, 1.9f);
        private string _field2 = "_field2_default";
        private float _field3 = 92.19f;
        private Vector3 _field4 = new Vector3(6.2f, 2.6f, 5.1f);
        private bool _field5 = false;
        private Vector3 _field6 = new Vector3(3.5f, 9.0f, 6.5f);
        private int _field7 = 74;
        private string _field8 = "_field8_default";
        private string _field9 = "_field9_default";
        private string _field10 = "_field10_default";
        private string _field11 = "_field11_default";

        public int Property0 { get => _field0; set => _field0 = value; }
        public Vector2 Property1 { get => _field1; set => _field1 = value; }
        public string Property2 { get => _field2; set => _field2 = value; }
        public float Property3 { get => _field3; set => _field3 = value; }
        public Vector3 Property4 { get => _field4; set => _field4 = value; }
        public bool Property5 { get => _field5; set => _field5 = value; }
        public Vector3 Property6 { get => _field6; set => _field6 = value; }
        public int Property7 { get => _field7; set => _field7 = value; }
        public string Property8 { get => _field8; set => _field8 = value; }
        public string Property9 { get => _field9; set => _field9 = value; }
        public string Property10 { get => _field10; set => _field10 = value; }
        public string Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = 178;
            _field1 = new Vector2(1f, 1f);
            _field2 = "Initialized__field2";
            _field3 = 155.11f;
            _field4 = new Vector3(1f, 1f, 1f);
            _field5 = true;
            _field6 = new Vector3(1f, 1f, 1f);
            _field7 = 105;
            _field8 = "Initialized__field8";
            _field9 = "Initialized__field9";
            _field10 = "Initialized__field10";
            _field11 = "Initialized__field11";
        }

        public int ExecuteAction0(float paramVal)
        {
            float localFactor = 3.84f;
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
                Debug.Log($"UI_ExecuteAction0 processed {resultList.Count} items.");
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

        public void ExecuteAction1(string paramVal)
        {
            float localFactor = 4.41f;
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
                Debug.Log($"UI_ExecuteAction1 processed {resultList.Count} items.");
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

        public float ExecuteAction2(Vector3 paramVal)
        {
            float localFactor = 1.33f;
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
                Debug.Log($"UI_ExecuteAction2 processed {resultList.Count} items.");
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

        public float ExecuteAction3(float paramVal)
        {
            float localFactor = 3.66f;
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
                Debug.Log($"UI_ExecuteAction3 processed {resultList.Count} items.");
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

        public string ExecuteAction4(int paramVal)
        {
            float localFactor = 1.51f;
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
                Debug.Log($"UI_ExecuteAction4 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction4_107";
        }

        public float ExecuteAction5(float paramVal)
        {
            float localFactor = 3.83f;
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
                Debug.Log($"UI_ExecuteAction5 processed {resultList.Count} items.");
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

        public string ExecuteAction6(Vector3 paramVal)
        {
            float localFactor = 4.71f;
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
                Debug.Log($"UI_ExecuteAction6 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction6_107";
        }

        public bool ExecuteAction7(int paramVal)
        {
            float localFactor = 1.86f;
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
                Debug.Log($"UI_ExecuteAction7 processed {resultList.Count} items.");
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

    }
}