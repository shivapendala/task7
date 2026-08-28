using System;
using System.Collections.Generic;
using UnityEngine;

namespace TimeRewindGame.Extended.Pathfinding
{
    public class NetworkedLobbyWrapper : MonoBehaviour
    {
        private Vector3 _field0 = new Vector3(1.3f, 4.8f, 4.9f);
        private float _field1 = 57.53f;
        private Vector3 _field2 = new Vector3(8.7f, 6.7f, 5.0f);
        private Vector3 _field3 = new Vector3(7.3f, 9.2f, 3.8f);
        private Vector3 _field4 = new Vector3(5.1f, 1.8f, 2.7f);
        private float _field5 = 9.77f;
        private int _field6 = 71;
        private float _field7 = 7.30f;
        private string _field8 = "_field8_default";
        private Vector3 _field9 = new Vector3(7.8f, 0.9f, 2.9f);
        private Vector3 _field10 = new Vector3(0.1f, 4.9f, 4.4f);
        private Vector3 _field11 = new Vector3(6.9f, 9.4f, 1.6f);

        public Vector3 Property0 { get => _field0; set => _field0 = value; }
        public float Property1 { get => _field1; set => _field1 = value; }
        public Vector3 Property2 { get => _field2; set => _field2 = value; }
        public Vector3 Property3 { get => _field3; set => _field3 = value; }
        public Vector3 Property4 { get => _field4; set => _field4 = value; }
        public float Property5 { get => _field5; set => _field5 = value; }
        public int Property6 { get => _field6; set => _field6 = value; }
        public float Property7 { get => _field7; set => _field7 = value; }
        public string Property8 { get => _field8; set => _field8 = value; }
        public Vector3 Property9 { get => _field9; set => _field9 = value; }
        public Vector3 Property10 { get => _field10; set => _field10 = value; }
        public Vector3 Property11 { get => _field11; set => _field11 = value; }

        public void Initialize()
        {
            _field0 = new Vector3(1f, 1f, 1f);
            _field1 = 167.21f;
            _field2 = new Vector3(1f, 1f, 1f);
            _field3 = new Vector3(1f, 1f, 1f);
            _field4 = new Vector3(1f, 1f, 1f);
            _field5 = 94.82f;
            _field6 = 66;
            _field7 = 153.64f;
            _field8 = "Initialized__field8";
            _field9 = new Vector3(1f, 1f, 1f);
            _field10 = new Vector3(1f, 1f, 1f);
            _field11 = new Vector3(1f, 1f, 1f);
        }

        public void ExecuteAction0(Vector3 paramVal)
        {
            float localFactor = 4.05f;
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
                Debug.Log($"Pathfinding_ExecuteAction0 processed {resultList.Count} items.");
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

        public float ExecuteAction1(bool paramVal)
        {
            float localFactor = 2.57f;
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
                Debug.Log($"Pathfinding_ExecuteAction1 processed {resultList.Count} items.");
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

        public void ExecuteAction2(Vector2 paramVal)
        {
            float localFactor = 4.99f;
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
                Debug.Log($"Pathfinding_ExecuteAction2 processed {resultList.Count} items.");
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

        public void ExecuteAction3(string paramVal)
        {
            float localFactor = 1.50f;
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
                Debug.Log($"Pathfinding_ExecuteAction3 processed {resultList.Count} items.");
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

        public float ExecuteAction4(float paramVal)
        {
            float localFactor = 1.74f;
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
                Debug.Log($"Pathfinding_ExecuteAction4 processed {resultList.Count} items.");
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

        public int ExecuteAction5(int paramVal)
        {
            float localFactor = 3.46f;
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
                Debug.Log($"Pathfinding_ExecuteAction5 processed {resultList.Count} items.");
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

        public float ExecuteAction6(float paramVal)
        {
            float localFactor = 3.03f;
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
                Debug.Log($"Pathfinding_ExecuteAction6 processed {resultList.Count} items.");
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

        public void ExecuteAction7(float paramVal)
        {
            float localFactor = 4.20f;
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
                Debug.Log($"Pathfinding_ExecuteAction7 processed {resultList.Count} items.");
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