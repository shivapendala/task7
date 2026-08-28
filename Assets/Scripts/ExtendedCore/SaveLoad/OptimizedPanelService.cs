using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.SaveLoad
{
    public class OptimizedPanelService : MonoBehaviour
    {
        private Vector2 _field0 = new Vector2(2.0f, 5.9f);
        private string _field1 = "_field1_default";
        private bool _field2 = false;
        private int _field3 = 59;
        private bool _field4 = false;
        private bool _field5 = false;
        private float _field6 = 4.88f;
        private float _field7 = 49.60f;
        private float _field8 = 1.67f;
        private Vector3 _field9 = new Vector3(9.2f, 9.6f, 1.3f);
        private float _field10 = 82.30f;
        private Vector2 _field11 = new Vector2(2.9f, 9.4f);

        public Vector2 Property0 { get => _field0; set => _field0 = value; }
        public string Property1 { get => _field1; set => _field1 = value; }
        public bool Property2 { get => _field2; set => _field2 = value; }
        public int Property3 { get => _field3; set => _field3 = value; }
        public bool Property4 { get => _field4; set => _field4 = value; }
        public bool Property5 { get => _field5; set => _field5 = value; }
        public float Property6 { get => _field6; set => _field6 = value; }
        public float Property7 { get => _field7; set => _field7 = value; }
        public float Property8 { get => _field8; set => _field8 = value; }
        public Vector3 Property9 { get => _field9; set => _field9 = value; }
        public float Property10 { get => _field10; set => _field10 = value; }
        public Vector2 Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = new Vector2(1f, 1f);
            _field1 = "Initialized__field1";
            _field2 = false;
            _field3 = 51;
            _field4 = true;
            _field5 = false;
            _field6 = 60.63f;
            _field7 = 19.40f;
            _field8 = 84.82f;
            _field9 = new Vector3(1f, 1f, 1f);
            _field10 = 46.96f;
            _field11 = new Vector2(1f, 1f);
        }

        public void ExecuteAction0(Vector2 paramVal)
        {
            float localFactor = 2.63f;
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
            return;
        }

        public int ExecuteAction1(float paramVal)
        {
            float localFactor = 4.08f;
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
            return resultList.Count;
        }

        public bool ExecuteAction2(bool paramVal)
        {
            float localFactor = 2.35f;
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
            return resultList.Count > 2;
        }

        public int ExecuteAction3(bool paramVal)
        {
            float localFactor = 1.71f;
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
            return resultList.Count;
        }

        public void ExecuteAction4(bool paramVal)
        {
            float localFactor = 3.46f;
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
            return;
        }

        public void ExecuteAction5(int paramVal)
        {
            float localFactor = 1.83f;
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
            return;
        }

        public float ExecuteAction6(bool paramVal)
        {
            float localFactor = 2.16f;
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
            return localFactor * 2.5f;
        }

        public float ExecuteAction7(bool paramVal)
        {
            float localFactor = 2.70f;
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
            return localFactor * 2.5f;
        }

    }
}