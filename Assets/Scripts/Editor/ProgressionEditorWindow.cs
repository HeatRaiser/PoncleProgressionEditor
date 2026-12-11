using System.Linq;
using UnityEngine;
using UnityEditor;

public class ProgressionEditorWindow : EditorWindow
{
    [SerializeField] private EconomyConfig defaultEconomy;
    private EconomyConfig economy;
    private SerializedObject serializedEconomy;
    private Vector2 scrollPosition;
    private int previewOwned;

    private int simulationMinutes;
    private int clicksPerSecond;
    private ProducerResult[] results;

    [MenuItem("Tools/Mana Progression Editor")]
    private static void Open()
    {
        GetWindow<ProgressionEditorWindow>("Mana Progression");
    }

    private void OnGUI()
    {
        EconomyConfig selected = (EconomyConfig)EditorGUILayout.ObjectField("Economy", economy, typeof(EconomyConfig), false);

        if (selected != economy || (selected != null && serializedEconomy == null))
        {
            economy = selected;
            serializedEconomy = economy != null ? new SerializedObject(economy) : null;
            results = null;
        }

        if (serializedEconomy == null)
            return;

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
        DrawSimulation();

        serializedEconomy.Update();
        EditorGUILayout.PropertyField(serializedEconomy.FindProperty("startingMana"));
        EditorGUILayout.PropertyField(serializedEconomy.FindProperty("manaPerClick"));
        EditorGUILayout.PropertyField(serializedEconomy.FindProperty("producers"), true);

        DrawRestoreDefaults();

        if (serializedEconomy.ApplyModifiedProperties())
        {
            results = null;
            economy.NotifyConfigChanged();
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Purchase price preview", EditorStyles.boldLabel);
        previewOwned = Mathf.Max(0, EditorGUILayout.IntField("Owned", previewOwned));

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Producer", EditorStyles.boldLabel, GUILayout.Width(EditorGUIUtility.labelWidth));
        EditorGUILayout.LabelField("Next Price", EditorStyles.boldLabel);
        EditorGUILayout.EndHorizontal();

        foreach (ProducerConfig producer in economy.producers)
            EditorGUILayout.LabelField(producer.producerName, $"{producer.GetCost(previewOwned)} Mana");

        EditorGUILayout.EndScrollView();
    }

    private void DrawSimulation()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Progression simulation", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();

        simulationMinutes = EditorGUILayout.IntSlider("Duration (minutes)", simulationMinutes, 1, 120);
        clicksPerSecond = EditorGUILayout.IntSlider("Clicks per second", clicksPerSecond, 1, 20);

        if (EditorGUI.EndChangeCheck())
            results = null;

        for (int i = 0; i < economy.producers.Count; i++)
        {
            ProducerConfig producer = economy.producers[i];

            if (string.IsNullOrWhiteSpace(producer.producerName))
            {
                results = null;
                EditorGUILayout.HelpBox($"Producer {i + 1} is missing a name.", MessageType.Warning);
                return;
            }
        }

        if (GUILayout.Button("Run Simulation"))
            results = ProgressionSimulator.Run(economy, simulationMinutes * 60, clicksPerSecond);

        if (results == null)
            return;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Simulation results", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Producer", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("First purchase", EditorStyles.boldLabel, GUILayout.Width(100));
        EditorGUILayout.LabelField("Owned", EditorStyles.boldLabel, GUILayout.Width(95));
        EditorGUILayout.EndHorizontal();

        var purchaseOrder = Enumerable.Range(0, results.Length).OrderBy(i => results[i].firstPurchaseSecond < 0
            ? int.MaxValue
            : results[i].firstPurchaseSecond);

        foreach (int i in purchaseOrder)
        {
            ProducerResult result = results[i];
            int second = result.firstPurchaseSecond;
            string time = "—";

            if (second >= 60)
                time = $"{second / 60}m {second % 60}s";
            else if (second >= 0)
                time = $"{second}s";

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(economy.producers[i].producerName);
            EditorGUILayout.LabelField(time, GUILayout.Width(100));
            EditorGUILayout.LabelField(result.owned.ToString(), GUILayout.Width(95));
            EditorGUILayout.EndHorizontal();
        }
    }

    private void DrawRestoreDefaults()
    {
        EditorGUILayout.Space();

        defaultEconomy = (EconomyConfig)EditorGUILayout.ObjectField("Default balance", defaultEconomy, typeof(EconomyConfig), false);

        using (new EditorGUI.DisabledScope(defaultEconomy == null || defaultEconomy == economy))
        {
            if (!GUILayout.Button("Restore Default Balance"))
                return;
        }

        serializedEconomy.FindProperty("startingMana").doubleValue = defaultEconomy.startingMana;
        serializedEconomy.FindProperty("manaPerClick").doubleValue = defaultEconomy.manaPerClick;

        SerializedProperty producers = serializedEconomy.FindProperty("producers");

        for (int i = 0; i < producers.arraySize; i++)
        {
            SerializedProperty producer = producers.GetArrayElementAtIndex(i);
            string name = producer.FindPropertyRelative("producerName").stringValue;

            ProducerConfig defaults = defaultEconomy.producers.Find(entry => entry != null && entry.producerName == name);

            if (defaults == null)
                continue;

            producer.FindPropertyRelative("baseCost").doubleValue = defaults.baseCost;
            producer.FindPropertyRelative("costMultiplier").doubleValue = defaults.costMultiplier;
            producer.FindPropertyRelative("gainPerUnit").doubleValue = defaults.gainPerUnit;
        }
    }
}
