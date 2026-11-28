#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RetroAuthUIBuilder : EditorWindow
{
    private TMP_FontAsset pixelFont;
    private bool saveAsPrefab = true;

    // Reference Image Color Palette
    private static readonly Color ColBlushBg     = new Color32(246, 236, 239, 255); // #F6ECEF
    private static readonly Color ColMauveBorder = new Color32(163, 91, 115, 255);  // #A35B73
    private static readonly Color ColPinkShadow  = new Color32(247, 197, 216, 255); // #F7C5D8
    private static readonly Color ColWhiteBox    = Color.white;
    private static readonly Color ColDotYellow   = new Color32(252, 211, 128, 255); // #FCD380
    private static readonly Color ColDotGreen    = new Color32(138, 226, 118, 255); // #8AE276
    private static readonly Color ColDotPink     = new Color32(248, 165, 194, 255); // #F8A5C2

    [MenuItem("Tools/UI/Build Retro Y2K Auth UI")]
    public static void ShowWindow()
    {
        GetWindow<RetroAuthUIBuilder>("Retro Auth UI Builder");
    }

    private void OnGUI()
    {
        GUILayout.Space(8);
        GUILayout.Label("Pastel Retro Y2K Login & Signup Generator", EditorStyles.boldLabel);
        GUILayout.Space(4);
        pixelFont = (TMP_FontAsset)EditorGUILayout.ObjectField(
            "Pixel TMP Font (Optional)", pixelFont, typeof(TMP_FontAsset), false);
        saveAsPrefab = EditorGUILayout.Toggle("Save as Prefab Asset", saveAsPrefab);

        GUILayout.Space(10);
        if (GUILayout.Button("Generate Login & Signup Panels", GUILayout.Height(38)))
        {
            BuildUI();
        }
    }

    private void BuildUI()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("AuthCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
        }

        // Root Container Panel
        GameObject rootAuth = new GameObject("RetroAuthRoot", typeof(RectTransform));
        rootAuth.transform.SetParent(canvas.transform, false);
        StretchFull(rootAuth.GetComponent<RectTransform>());

        // 1. Build Login Panel
        GameObject loginPanel = CreateAuthPanel(rootAuth.transform, "LoginPanel", "LOGIN", new Vector2(540, 520), out Transform loginBody);
        TMP_InputField loginUser = CreateRetroInputField(loginBody, "LoginUsernameInput", "USERNAME", "Enter username...", TMP_InputField.ContentType.Standard, new Vector2(0, 80));
        TMP_InputField loginPass = CreateRetroInputField(loginBody, "LoginPasswordInput", "PASSWORD", "••••••••", TMP_InputField.ContentType.Password, new Vector2(0, -60));
        Button loginBtn = CreateRetroButton(loginBody, "LoginSubmitButton", "ENTER", ColDotGreen, new Vector2(0, -180), new Vector2(220, 56));
        Button toSignupBtn = CreateLinkButton(loginBody, "SwitchToSignupButton", "NO ACCOUNT? SIGN UP ->", new Vector2(0, -230));

        // 2. Build Signup Panel
        GameObject signupPanel = CreateAuthPanel(rootAuth.transform, "SignupPanel", "SIGN UP", new Vector2(540, 760), out Transform signupBody);
        TMP_InputField signupUser = CreateRetroInputField(signupBody, "SignupUsernameInput", "USERNAME", "Choose username...", TMP_InputField.ContentType.Standard, new Vector2(0, 195));
        TMP_InputField signupEmail = CreateRetroInputField(signupBody, "SignupEmailInput", "EMAIL", "you@domain.com", TMP_InputField.ContentType.EmailAddress, new Vector2(0, 65));
        TMP_InputField signupPass = CreateRetroInputField(signupBody, "SignupPasswordInput", "PASSWORD", "••••••••", TMP_InputField.ContentType.Password, new Vector2(0, -65));
        TMP_InputField signupConfirm = CreateRetroInputField(signupBody, "SignupConfirmPasswordInput", "CONFIRM PASSWORD", "••••••••", TMP_InputField.ContentType.Password, new Vector2(0, -195));
        Button signupBtn = CreateRetroButton(signupBody, "SignupSubmitButton", "CREATE ACCOUNT", ColDotPink, new Vector2(0, -305), new Vector2(280, 56));
        Button toLoginBtn = CreateLinkButton(signupBody, "SwitchToLoginButton", "<- BACK TO LOGIN", new Vector2(0, -352));

        // Wire RetroAuthController automatically
        RetroAuthController controller = rootAuth.AddComponent<RetroAuthController>();
        controller.loginPanel = loginPanel;
        controller.signupPanel = signupPanel;
        controller.loginUsernameInput = loginUser;
        controller.loginPasswordInput = loginPass;
        controller.loginSubmitButton = loginBtn;
        controller.signupUsernameInput = signupUser;
        controller.signupEmailInput = signupEmail;
        controller.signupPasswordInput = signupPass;
        controller.signupConfirmPasswordInput = signupConfirm;
        controller.signupSubmitButton = signupBtn;

        // Wire panel switching buttons
        UnityEditor.Events.UnityEventTools.AddVoidPersistentListener(toSignupBtn.onClick, controller.ShowSignupPanel);
        UnityEditor.Events.UnityEventTools.AddVoidPersistentListener(toLoginBtn.onClick, controller.ShowLoginPanel);

        signupPanel.SetActive(false);

        if (saveAsPrefab)
        {
            if (!AssetDatabase.IsValidFolder("Assets/RetroY2KAuth/Prefabs"))
            {
                if (!AssetDatabase.IsValidFolder("Assets/RetroY2KAuth"))
                    AssetDatabase.CreateFolder("Assets", "RetroY2KAuth");
                AssetDatabase.CreateFolder("Assets/RetroY2KAuth", "Prefabs");
            }
            string prefabPath = "Assets/RetroY2KAuth/Prefabs/RetroAuthPanel.prefab";
            PrefabUtility.SaveAsPrefabAssetAndConnect(rootAuth, prefabPath, InteractionMode.UserAction);
            Debug.Log("Saved reusable Prefab to: " + prefabPath);
        }

        Selection.activeGameObject = rootAuth;
        Debug.Log("Retro Y2K Login & Signup Panels created and wired!");
    }

    private GameObject CreateAuthPanel(Transform parent, string panelName, string headerTitle, Vector2 size, out Transform bodyTransform)
    {
        GameObject panel = new GameObject(panelName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);
        StretchFull(panel.GetComponent<RectTransform>());
        panel.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);

        GameObject shadow = CreateOutlinedBox(panel.transform, panelName + "_Shadow", size, ColPinkShadow, ColPinkShadow, 0f);
        shadow.GetComponent<RectTransform>().anchoredPosition = new Vector2(-12, -14);

        GameObject body = CreateOutlinedBox(panel.transform, panelName + "_Window", size, ColBlushBg, ColMauveBorder, 5f);
        bodyTransform = body.transform;

        GameObject header = new GameObject("HeaderBar", typeof(RectTransform));
        header.transform.SetParent(bodyTransform, false);
        RectTransform headerRT = header.GetComponent<RectTransform>();
        headerRT.anchorMin = new Vector2(0, 1);
        headerRT.anchorMax = new Vector2(1, 1);
        headerRT.pivot = new Vector2(0.5f, 1);
        headerRT.sizeDelta = new Vector2(0, 70);
        headerRT.anchoredPosition = Vector2.zero;

        TextMeshProUGUI titleTMP = CreateTMPText(header.transform, "WindowTitleText", headerTitle, 28, TextAlignmentOptions.Left);
        RectTransform titleRT = titleTMP.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0, 0.5f);
        titleRT.anchorMax = new Vector2(0.6f, 0.5f);
        titleRT.anchoredPosition = new Vector2(30, -4);
        titleRT.sizeDelta = new Vector2(260, 44);

        CreateWindowDot(header.transform, "Dot_Yellow", ColDotYellow, new Vector2(-115, -35));
        CreateWindowDot(header.transform, "Dot_Green",  ColDotGreen,  new Vector2(-75,  -35));
        CreateWindowDot(header.transform, "Dot_Pink",   ColDotPink,   new Vector2(-35,  -35));

        return panel;
    }

    private TMP_InputField CreateRetroInputField(Transform parent, string inputName, string labelText, string placeholderStr, TMP_InputField.ContentType contentType, Vector2 pos)
    {
        GameObject card = CreateOutlinedBox(parent, inputName + "_Card", new Vector2(480, 114), ColBlushBg, ColMauveBorder, 4f);
        card.GetComponent<RectTransform>().anchoredPosition = pos;

        TextMeshProUGUI label = CreateTMPText(card.transform, inputName + "_Label", labelText, 20, TextAlignmentOptions.Left);
        RectTransform labelRT = label.GetComponent<RectTransform>();
        labelRT.anchorMin = new Vector2(0, 1);
        labelRT.anchorMax = new Vector2(1, 1);
        labelRT.pivot = new Vector2(0, 1);
        labelRT.anchoredPosition = new Vector2(18, -10);
        labelRT.sizeDelta = new Vector2(-36, 30);

        GameObject inputObj = CreateOutlinedBox(card.transform, inputName, new Vector2(444, 56), ColWhiteBox, ColMauveBorder, 3.5f);
        RectTransform inputRT = inputObj.GetComponent<RectTransform>();
        inputRT.anchorMin = new Vector2(0.5f, 0);
        inputRT.anchorMax = new Vector2(0.5f, 0);
        inputRT.pivot = new Vector2(0.5f, 0);
        inputRT.anchoredPosition = new Vector2(0, 14);

        TMP_InputField inputField = inputObj.AddComponent<TMP_InputField>();
        inputField.targetGraphic = inputObj.GetComponent<Image>();
        inputField.contentType = contentType;

        GameObject textArea = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
        textArea.transform.SetParent(inputObj.transform, false);
        RectTransform areaRT = textArea.GetComponent<RectTransform>();
        areaRT.anchorMin = Vector2.zero;
        areaRT.anchorMax = Vector2.one;
        areaRT.offsetMin = new Vector2(14, 6);
        areaRT.offsetMax = new Vector2(-14, -6);

        TextMeshProUGUI placeholder = CreateTMPText(textArea.transform, "Placeholder", placeholderStr, 20, TextAlignmentOptions.MidlineLeft);
        placeholder.color = new Color32(163, 91, 115, 110);
        StretchFull(placeholder.GetComponent<RectTransform>());

        TextMeshProUGUI textComp = CreateTMPText(textArea.transform, "Text", "", 22, TextAlignmentOptions.MidlineLeft);
        StretchFull(textComp.GetComponent<RectTransform>());

        inputField.textViewport = areaRT;
        inputField.placeholder = placeholder;
        inputField.textComponent = textComp;

        return inputField;
    }

    private Button CreateRetroButton(Transform parent, string btnName, string label, Color fillColor, Vector2 pos, Vector2 size)
    {
        GameObject shadow = CreateOutlinedBox(parent, btnName + "_Shadow", size, ColPinkShadow, ColPinkShadow, 0f);
        shadow.GetComponent<RectTransform>().anchoredPosition = pos + new Vector2(-5, -6);

        GameObject btnObj = CreateOutlinedBox(parent, btnName, size, fillColor, ColMauveBorder, 4f);
        btnObj.GetComponent<RectTransform>().anchoredPosition = pos;

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnObj.GetComponent<Image>();

        TextMeshProUGUI txt = CreateTMPText(btnObj.transform, btnName + "_Text", label, 20, TextAlignmentOptions.Center);
        StretchFull(txt.GetComponent<RectTransform>());
        return btn;
    }

    private Button CreateLinkButton(Transform parent, string btnName, string label, Vector2 pos)
    {
        GameObject btnObj = new GameObject(btnName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        btnObj.transform.SetParent(parent, false);
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(360, 34);
        rt.anchoredPosition = pos;
        btnObj.GetComponent<Image>().color = new Color(0, 0, 0, 0);

        Button btn = btnObj.AddComponent<Button>();
        TextMeshProUGUI txt = CreateTMPText(btnObj.transform, btnName + "_Text", label, 15, TextAlignmentOptions.Center);
        StretchFull(txt.GetComponent<RectTransform>());
        return btn;
    }

    private GameObject CreateOutlinedBox(Transform parent, string name, Vector2 size, Color fill, Color outlineColor, float outlineWidth)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        obj.transform.SetParent(parent, false);
        obj.GetComponent<RectTransform>().sizeDelta = size;

        Image img = obj.GetComponent<Image>();
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        img.color = fill;

        if (outlineWidth > 0f)
        {
            Outline outline = obj.AddComponent<Outline>();
            outline.effectColor = outlineColor;
            outline.effectDistance = new Vector2(outlineWidth, -outlineWidth);
        }
        return obj;
    }

    private void CreateWindowDot(Transform parent, string name, Color fill, Vector2 pos)
    {
        GameObject dot = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        dot.transform.SetParent(parent, false);
        RectTransform rt = dot.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.one;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = new Vector2(26, 26);
        rt.anchoredPosition = pos;

        Image img = dot.GetComponent<Image>();
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        img.color = fill;

        Outline outline = dot.AddComponent<Outline>();
        outline.effectColor = ColMauveBorder;
        outline.effectDistance = new Vector2(3f, -3f);
    }

    private TextMeshProUGUI CreateTMPText(Transform parent, string name, string content, float fontSize, TextAlignmentOptions align)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.alignment = align;
        tmp.color = ColMauveBorder;
        tmp.fontStyle = FontStyles.Bold;
        if (pixelFont != null) tmp.font = pixelFont;
        return tmp;
    }

    private void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
    }
}
#endif
