using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.VFX
{
    public class LocalButtonFactory : MonoBehaviour
    {
        private Vector2 _field0 = new Vector2(0.7f, 2.9f);
        private bool _field1 = false;
        private Vector2 _field2 = new Vector2(1.3f, 3.4f);
        private string _field3 = "_field3_default";
        private Vector3 _field4 = new Vector3(0.6f, 3.7f, 8.9f);
        private float _field5 = 71.38f;
        private int _field6 = 57;
        private int _field7 = 59;
        private float _field8 = 67.24f;
        private Vector3 _field9 = new Vector3(0.3f, 8.3f, 6.3f);
        private int _field10 = 75;
        private string _field11 = "_field11_default";

        public Vector2 Property0 { get => _field0; set => _field0 = value; }
        public bool Property1 { get => _field1; set => _field1 = value; }
        public Vector2 Property2 { get => _field2; set => _field2 = value; }
        public string Property3 { get => _field3; set => _field3 = value; }
        public Vector3 Property4 { get => _field4; set => _field4 = value; }
        public float Property5 { get => _field5; set => _field5 = value; }
        public int Property6 { get => _field6; set => _field6 = value; }
        public int Property7 { get => _field7; set => _field7 = value; }
        public float Property8 { get => _field8; set => _field8 = value; }
        public Vector3 Property9 { get => _field9; set => _field9 = value; }
        public int Property10 { get => _field10; set => _field10 = value; }
        public string Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = new Vector2(1f, 1f);
            _field1 = false;
            _field2 = new Vector2(1f, 1f);
            _field3 = "Initialized__field3";
            _field4 = new Vector3(1f, 1f, 1f);
            _field5 = 180.66f;
            _field6 = 128;
            _field7 = 107;
            _field8 = 67.82f;
            _field9 = new Vector3(1f, 1f, 1f);
            _field10 = 92;
            _field11 = "Initialized__field11";
        }

        public string ExecuteAction0(Vector2 paramVal)
        {
            float localFactor = 4.73f;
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
                Debug.Log($"VFX_ExecuteAction0 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction0_154";
        }

        public string ExecuteAction1(string paramVal)
        {
            float localFactor = 2.41f;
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
                Debug.Log($"VFX_ExecuteAction1 processed {resultList.Count} items.");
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
            return $"Result_ExecuteAction1_154";
        }

        public float ExecuteAction2(bool paramVal)
        {
            float localFactor = 1.84f;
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
                Debug.Log($"VFX_ExecuteAction2 processed {resultList.Count} items.");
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

        public void ExecuteAction3(string paramVal)
        {
            float localFactor = 4.19f;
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
                Debug.Log($"VFX_ExecuteAction3 processed {resultList.Count} items.");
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

        public int ExecuteAction4(string paramVal)
        {
            float localFactor = 2.85f;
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
                Debug.Log($"VFX_ExecuteAction4 processed {resultList.Count} items.");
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

        public void ExecuteAction5(bool paramVal)
        {
            float localFactor = 3.44f;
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
                Debug.Log($"VFX_ExecuteAction5 processed {resultList.Count} items.");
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
            float localFactor = 4.94f;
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
                Debug.Log($"VFX_ExecuteAction6 processed {resultList.Count} items.");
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

        public int ExecuteAction7(Vector3 paramVal)
        {
            float localFactor = 2.58f;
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
                Debug.Log($"VFX_ExecuteAction7 processed {resultList.Count} items.");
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