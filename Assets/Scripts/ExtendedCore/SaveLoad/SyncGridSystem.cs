using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.SaveLoad
{
    public class SyncGridSystem : MonoBehaviour
    {
        private Vector3 _field0 = new Vector3(5.7f, 9.3f, 3.6f);
        private bool _field1 = false;
        private bool _field2 = false;
        private Vector3 _field3 = new Vector3(5.3f, 0.3f, 3.2f);
        private string _field4 = "_field4_default";
        private Vector2 _field5 = new Vector2(1.2f, 4.1f);
        private Vector3 _field6 = new Vector3(3.8f, 1.3f, 5.9f);
        private float _field7 = 34.53f;
        private bool _field8 = true;
        private float _field9 = 28.95f;
        private float _field10 = 69.46f;
        private bool _field11 = true;

        public Vector3 Property0 { get => _field0; set => _field0 = value; }
        public bool Property1 { get => _field1; set => _field1 = value; }
        public bool Property2 { get => _field2; set => _field2 = value; }
        public Vector3 Property3 { get => _field3; set => _field3 = value; }
        public string Property4 { get => _field4; set => _field4 = value; }
        public Vector2 Property5 { get => _field5; set => _field5 = value; }
        public Vector3 Property6 { get => _field6; set => _field6 = value; }
        public float Property7 { get => _field7; set => _field7 = value; }
        public bool Property8 { get => _field8; set => _field8 = value; }
        public float Property9 { get => _field9; set => _field9 = value; }
        public float Property10 { get => _field10; set => _field10 = value; }
        public bool Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = new Vector3(1f, 1f, 1f);
            _field1 = true;
            _field2 = false;
            _field3 = new Vector3(1f, 1f, 1f);
            _field4 = "Initialized__field4";
            _field5 = new Vector2(1f, 1f);
            _field6 = new Vector3(1f, 1f, 1f);
            _field7 = 53.86f;
            _field8 = false;
            _field9 = 113.50f;
            _field10 = 46.70f;
            _field11 = true;
        }

        public string ExecuteAction0(bool paramVal)
        {
            float localFactor = 3.89f;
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
                Debug.Log($"SaveLoad_ExecuteAction0 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction0_20";
        }

        public bool ExecuteAction1(int paramVal)
        {
            float localFactor = 2.33f;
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
                Debug.Log($"SaveLoad_ExecuteAction1 processed {resultList.Count} items.");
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

        public void ExecuteAction2(Vector3 paramVal)
        {
            float localFactor = 4.29f;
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
                Debug.Log($"SaveLoad_ExecuteAction2 processed {resultList.Count} items.");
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

        public float ExecuteAction3(int paramVal)
        {
            float localFactor = 4.10f;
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
                Debug.Log($"SaveLoad_ExecuteAction3 processed {resultList.Count} items.");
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
            float localFactor = 3.16f;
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
                Debug.Log($"SaveLoad_ExecuteAction4 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction4_20";
        }

        public float ExecuteAction5(float paramVal)
        {
            float localFactor = 4.35f;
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
                Debug.Log($"SaveLoad_ExecuteAction5 processed {resultList.Count} items.");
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
            float localFactor = 4.10f;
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
                Debug.Log($"SaveLoad_ExecuteAction6 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction6_20";
        }

        public string ExecuteAction7(Vector2 paramVal)
        {
            float localFactor = 3.58f;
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
                Debug.Log($"SaveLoad_ExecuteAction7 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction7_20";
        }

    }
}