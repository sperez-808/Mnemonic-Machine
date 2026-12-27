using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class QuantumLabController : MonoBehaviour
{
    [Serializable] private class Distribution { public float[] probability_values; }
    [Serializable] private class SimulationResult { public Distribution ideal, noisy; }
    private enum View { Intro, Circuit, Scenarios, Investigation, Tutorial, Expanded }
    private enum Popup { None, Marked, Shots, Cause }
    private class Scenario
    {
        public string title, story, answer, solution;
        public string[] hints;
        public int qubits, iterations, shots, startTarget;
        public float one, two, read;
        public Func<QuantumLabController, float, bool> meets;
        public Scenario(string title, string story, string answer, string solution, string[] hints,
            int qubits, int iterations, int shots, float one, float two, float read,
            Func<QuantumLabController, float, bool> meets, int startTarget=-1)
        {
            this.title=title; this.story=story; this.answer=answer; this.solution=solution;
            this.hints=hints; this.qubits=qubits; this.iterations=iterations; this.shots=shots;
            this.one=one; this.two=two; this.read=read; this.meets=meets; this.startTarget=startTarget;
        }
    }
    private readonly Scenario[] scenarios = {
        new Scenario("Scenario 01",
            "A research team finds the marked record too rarely. Improve the search while keeping the one-qubit setting at its starting value.",
            "Two-qubit gate errors", "Set two-qubit noise to 3% or less and obtain at least 85% marked-state outcomes.",
            new[]{"More shots cannot repair errors in the circuit.", "Compare errors on gates that act on one and two qubits.", "Hold the one-qubit setting fixed and compare the marked-state frequency as you lower the two-qubit setting.", "Look for a two-qubit setting at or below 3% that brings success above 85%."},
            2, 1, 1024, .01f, .18f, 0, (lab, p) => Mathf.Abs(lab.one-.01f)<.001f && lab.qubits==2 && lab.iterations==1 && lab.read==0 && lab.two<=.0301f && p>=.85f),
        new Scenario("Scenario 02",
            "A researcher repeats the search to make it more reliable. The marked record becomes harder to find. Restore the search using as few repetitions as possible.",
            "Grover iteration count", "For eight states and one marked state, two iterations give about 94.5% ideal success.",
            new[]{"The chance of finding a target can rise and fall as the search repeats.", "The useful repetition count depends on the search space.", "Compare the second and fourth iterations in the same eight-state search.", "The second iteration is near the first peak for eight states."},
            3, 4, 1024, 0, 0, 0, (lab, p) => lab.qubits==3 && lab.iterations==2 && lab.one==0 && lab.two==0 && lab.read==0 && p>=.85f),
        new Scenario("Scenario 03",
            "The circuit appears correct, yet the recorded bits often disagree with the prepared state. Restore reliable reporting without changing the gate settings.",
            "Readout errors", "Reduce readout error to 3% or less and obtain at least 90% marked-state outcomes.",
            new[]{"An error can occur when a result is recorded.", "Look for a setting that acts after the gates.", "Keep the gate settings at zero while changing the detector setting.", "Look for a readout setting of 3% or less."},
            2, 1, 1024, 0, 0, .18f, (lab, p) => lab.qubits==2 && lab.iterations==1 && lab.one==0 && lab.two==0 && lab.read<=.0301f && p>=.90f),
        new Scenario("Scenario 04",
            "Repeated runs produce fluctuating estimates. Collect a more precise estimate while preserving the original noise and search settings.",
            "Sampling uncertainty", "Use at least 4,096 shots. More samples reduce uncertainty without removing the underlying noise.",
            new[]{"Finite samples fluctuate.", "The number of measurements affects precision.", "Compare 256 shots with a larger sample while keeping the settings fixed.", "Try at least 4,096 shots to reduce sampling uncertainty."},
            3, 2, 256, .01f, .03f, .02f, (lab, p) => lab.shots[lab.shotIndex]>=4096 && Mathf.Abs(lab.one-.01f)<.001f && Mathf.Abs(lab.two-.03f)<.001f && Mathf.Abs(lab.read-.02f)<.001f && lab.qubits==3 && lab.iterations==2),
        new Scenario("Scenario 05",
            "A request specifies record 10, but the search consistently returns 01. Make the search return the requested record while keeping the two-qubit circuit noiseless.",
            "Marked state mismatch", "Select 10 as the marked state. The oracle will then identify the requested record.",
            new[]{"The circuit may be searching for a different record.", "Compare the requested bit string with the selected one.", "Keep two qubits and one iteration with noise disabled.", "Select 10 as the marked state and run again."},
            2, 1, 1024, 0, 0, 0, (lab, p) => lab.qubits==2 && lab.target==2 && lab.iterations==1 && lab.one==0 && lab.two==0 && lab.read==0 && p>=.98f, 1),
        new Scenario("Scenario 06",
            "A collection now holds 16 records, including 1010. Reconfigure the noiseless search to find that record with at least 90% success.",
            "Search space size", "Use four qubits, mark 1010, and apply three iterations for about 96% ideal success.",
            new[]{"Count the possible bit strings in the collection.", "Four qubits represent 16 possible records.", "After changing the search size, select the requested record and reconsider the repetition count.", "Try four qubits, target 1010, and three iterations with noise disabled."},
            3, 2, 1024, 0, 0, 0, (lab, p) => lab.qubits==4 && lab.target==10 && lab.iterations==3 && lab.one==0 && lab.two==0 && lab.read==0 && p>=.90f),
        new Scenario("Scenario 07",
            "A two-qubit search loses much of its success even though the detector is reliable and operations involving both qubits are clean. Restore at least 94% success.",
            "One-qubit gate errors", "Reduce one-qubit noise to 0.5% or less while keeping the other error settings at zero.",
            new[]{"Errors can enter before the final measurement.", "Look at the operations that prepare individual qubits.", "Keep two-qubit and readout errors at zero while varying the remaining noise.", "Try one-qubit noise of 0.5% or less."},
            2, 1, 1024, .20f, 0, 0, (lab, p) => lab.qubits==2 && lab.iterations==1 && lab.one<=.0051f && lab.two==0 && lab.read==0 && p>=.94f),
        new Scenario("Scenario 08",
            "A larger search has strong ideal results but poor recorded success. Single-qubit operations and readout have been checked. Recover at least 80% success without changing the search size.",
            "Two-qubit gate errors", "For the three-qubit search, reduce two-qubit noise to 0.2% or less and keep the other errors at zero.",
            new[]{"Compare the no-noise and with-noise results.", "Consider the operations used to connect qubits.", "Keep the three-qubit search and two iterations fixed while changing the remaining noise.", "Try two-qubit noise of 0.2% or less."},
            3, 2, 4096, 0, .12f, 0, (lab, p) => lab.qubits==3 && lab.iterations==2 && lab.one==0 && lab.two<=.0021f && lab.read==0 && p>=.80f),
        new Scenario("Scenario 09",
            "An eight-record search produces a good internal state, but the final report contains too many incorrect bits. Preserve the circuit settings and restore at least 90% marked-state outcomes.",
            "Readout errors", "Keep the gates unchanged and lower readout error to 0.5% or less.",
            new[]{"The internal state and the recorded bit string can differ.", "Compare errors during computation with errors during reporting.", "Keep the gate settings at zero and adjust the reporting model.", "Try a readout setting of 0.5% or less."},
            3, 2, 4096, 0, 0, .18f, (lab, p) => lab.qubits==3 && lab.iterations==2 && lab.one==0 && lab.two==0 && lab.read<=.0051f && p>=.90f),
        new Scenario("Scenario 10",
            "A 16-record search returns the desired record less than half the time. With noise disabled, tune the search to exceed 95% success using the fewest iterations.",
            "Grover iteration count", "Three iterations give about 96% ideal success for 16 states and one marked state.",
            new[]{"The circuit is already noiseless.", "The number of times the search pair repeats affects success.", "Compare two and three iterations with the same 16-state search.", "Three iterations reach the first high-success region."},
            4, 1, 4096, 0, 0, 0, (lab, p) => lab.qubits==4 && lab.iterations==3 && lab.one==0 && lab.two==0 && lab.read==0 && p>=.95f)
    };
    private readonly string[] causes = {
        "Two-qubit gate errors", "Grover iteration count", "Readout errors",
        "Sampling uncertainty", "One-qubit gate errors", "Marked state mismatch", "Search space size"
    };
    private readonly string[] stages = {"Prepare", "Oracle", "Diffuse", "Measure"};
    private readonly string[] stageInfo = {
        "Hadamard gates prepare an equal superposition of the possible search states. The circuit then repeats the oracle and diffuser together before measuring.",
        "The oracle checks the search states against the selected target and flips the marked state's phase. This phase change leaves its probability unchanged for now, but lets the diffuser distinguish it through interference.",
        "The diffuser combines the states' amplitudes by reflecting each about their mean. After the oracle's phase flip, this interference can increase the chance of measuring the target. One oracle and one diffuser form an iteration.",
        "After the selected number of oracle–diffuser iterations, measurement records a bit string. Gate and readout errors can reduce the marked-state frequency."
    };
    private readonly string[] topics = {
        "Qubits",
        "Marked states",
        "Grover iterations",
        "Gate noise",
        "Readout errors",
        "Measurement shots",
        "Reading the outcomes",
        "Circuit symbols"
    };
    private readonly string[] lessons = {
        "A qubit is the basic unit of quantum information. When measured, it gives a 0 or 1, but before measurement its state can be a superposition of both. In this lab, the number of qubits sets the size of the search space. Two qubits give four possible bit strings, while three give eight.",
        "A marked state is the bit string the search is looking for. The oracle recognizes that state and changes its phase, allowing the diffuser to increase its chance of being measured. Choosing a different marked state changes what the circuit searches for. The bit string is displayed from the highest-numbered qubit to q0.",
        "After the search states are prepared, a Grover iteration applies the oracle and then the diffuser. The selected marked state tells the oracle what to look for. The pair repeats before measurement, and too many repetitions can make the target less likely again. The useful count depends on the search space.",
        "Quantum gates change the state of one or more qubits. Imperfect gates can introduce errors during the computation, so this lab lets you vary the noise on one-qubit and two-qubit gates separately. These settings control depolarizing noise, which tends to spread the outcome probabilities. The effect also depends on how many gates the circuit uses.",
        "When a detector reads a qubit, it converts the measurement into a recorded 0 or 1. Sometimes it reports the opposite bit. The dial sets the probability of that reporting error for each bit in this simulation. Raising it deliberately introduces more errors so you can study their effect. Lowering it models more reliable readout. The dial does not run a mitigation procedure.",
        "A shot is one execution of the circuit followed by a measurement. The simulator repeats this process to estimate how often each state appears. More shots usually make those estimates steadier, but they do not remove errors from the gates or detector. Try changing the shot count while keeping the other settings fixed.",
        "Both columns show the fraction of shots that produced each bit string. No noise runs the circuit with gate and readout errors disabled. With noise runs it using your current error settings. Both are sampled results, so they can fluctuate. The no-noise column is a reference for comparison, not a prediction of how much noise will occur.",
        "The circuit view groups operations into four stages. H prepares the qubits, O changes the target's phase, D uses interference to increase its chance of being measured, and M records the result. O and D repeat together for the selected number of iterations."
    };
    private readonly string[] introLessons = {
        "Start with the qubits. Each qubit can be measured as 0 or 1, and its quantum state can combine both possibilities before measurement. Together, the qubits define the bit strings the search can explore. Try selecting two or three to see how the search space changes.",
        "The marked state is the bit string you want to find. The oracle recognizes it and changes its phase. Grover's diffuser then uses that phase difference to make the marked state more likely to appear when you measure. Select a different state to change the search target.",
        "Once the qubits are prepared, one Grover iteration applies the oracle followed by the diffuser. The marked state tells the oracle which target to identify. Repeating the pair can help find it, although too many repetitions can reduce the chance again.",
        "Gates change the state as the circuit runs. When those operations are imperfect, their errors can alter the final distribution. Use the two gate-noise controls to vary the strength of errors on one-qubit and two-qubit operations. The effect depends on the gates the circuit uses.",
        "A detector can report 1 when it should report 0, or vice versa. The readout dial lets you simulate that mistake. Turn it up to introduce more reporting errors and down to model more reliable readout. This lets you compare errors at measurement with errors introduced by gates.",
        "A shot is one run followed by a measurement. The simulator repeats the circuit for the number of shots you choose and counts the results. More shots usually give a steadier estimate of the probabilities, while the gate and readout settings still determine how errors affect the circuit.",
        "The outcomes panel compares two sets of measurements using the same target, iterations and shot count. No noise disables gate and readout errors. With noise uses your selected settings. Each percentage is the share of shots that produced that bit string, so both columns can vary between runs.",
        "The circuit panel shows the search in four stages. H prepares a superposition, O changes the marked state's phase, D uses interference to make the target more likely, and M measures the result. O and D repeat as a pair before M. Use Next to explore each stage."
    };
    private readonly int[] shots = {256, 1024, 4096, 10000};
    private readonly Color bg = new Color32(13,20,34,255), panel = new Color32(24,35,53,255),
        inset = new Color32(34,48,69,255), accent = new Color32(65,210,201,255),
        teal = new Color32(28,112,116,255), blue = new Color32(102,151,244,255),
        muted = new Color32(164,183,204,255), white = new Color32(237,244,250,255);
    private readonly List<Image> activeGates = new List<Image>();
    private float gateStart;
    private Font font;
    private RectTransform root, content, results;
    private CanvasScaler canvasScaler;
    private bool stacked;
    private float ControlLeft => stacked ? .04f : .025f;
    private float ControlRight => stacked ? .96f : .295f;
    private float ControlBottom => stacked ? .55f : .095f;
    private float ControlTop => stacked ? .91f : .90f;
    private Text oneLabel, twoLabel, readLabel, status;
    private View view = View.Circuit, tutorialReturn = View.Circuit, introReturn = View.Circuit;
    private Popup popup = Popup.None;
    private int introPage;
    private Sprite circleSprite;
    private const string IntroKey = "MnemonicStudio.Introduction.v1";
    private int qubits=2, target=3, iterations=1, shotIndex=1, stage, visited=1;
    private int selectedScenario, activeScenario=-1, hint, answer=-1, topic, revision, resultRevision=-1;
    private float one=.01f, two=.05f, read;
    private float[] ideal, noisy;
    private string message = "Ready. Adjust settings and run the simulation.";
    private bool running, solved;
    private readonly bool[] completed = new bool[10];
    private readonly Stack<CaseSnapshot> history = new Stack<CaseSnapshot>();
    private const string CompletionKey = "MnemonicStudio.Completed.v1.";
    private string lastEditKey;
    private float lastEditTime;
    private bool revealed;
    private struct CaseSnapshot
    {
        public int qubits, target, iterations, shotIndex, hint, answer;
        public float one, two, read;
        public bool solved, revealed, completed;
    }
    private void Remember(string key=null)
    {
        if(activeScenario<0) return;
        float now=Time.unscaledTime;
        if(key!=null && key==lastEditKey && now-lastEditTime<.7f)
        { lastEditTime=now; return; }
        history.Push(new CaseSnapshot {
            qubits=qubits, target=target, iterations=iterations, shotIndex=shotIndex,
            one=one, two=two, read=read, hint=hint, answer=answer,
            solved=solved, revealed=revealed, completed=completed[activeScenario]
        });
        lastEditKey=key; lastEditTime=now;
    }
    private void SaveCompletion(int index, bool value)
    {
        completed[index]=value;
        PlayerPrefs.SetInt(CompletionKey+index,value?1:0); PlayerPrefs.Save();
    }
    private int CompletedCount()
    {
        int count=0; foreach(bool done in completed) if(done) count++;
        return count;
    }
    private void UndoCase()
    {
        if(activeScenario<0 || history.Count==0) { message="No changes to undo in this case."; if(status!=null) status.text=message; return; }
        var old=history.Pop(); lastEditKey=null;
        qubits=old.qubits; target=old.target; iterations=old.iterations; shotIndex=old.shotIndex;
        one=old.one; two=old.two; read=old.read; hint=old.hint; answer=old.answer;
        solved=old.solved; revealed=old.revealed; SaveCompletion(activeScenario,old.completed);
        revision++; resultRevision=-1; ideal=null; noisy=null;
        message="Last change undone. Run the simulation to refresh the outcomes.";
        Change(View.Investigation);
    }

    private void Start()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (EventSystem.current == null)
        {
            var events = new GameObject("Lab Event System", typeof(EventSystem));
            events.transform.SetParent(transform, false);
            events.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }
        var canvasObject = new GameObject("Quantum Lab Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        canvasScaler = canvasObject.GetComponent<CanvasScaler>();
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        SetLayoutMode(IsPortraitLayout());
        root = canvasObject.GetComponent<RectTransform>();
        for(int i=0;i<completed.Length;i++) completed[i]=PlayerPrefs.GetInt(CompletionKey+i,0)==1;
        circleSprite=MakeCircle();
        if(!PlayerPrefs.HasKey(IntroKey)) view=View.Intro;
        Render();
    }

    private bool IsPortraitLayout()
    {
        return Screen.height>0 && (float)Screen.width/Screen.height<1.15f;
    }
    private void SetLayoutMode(bool portrait)
    {
        stacked=portrait;
        if(canvasScaler==null) return;
        canvasScaler.referenceResolution=stacked ? new Vector2(900,1600) : new Vector2(1600,900);
        canvasScaler.matchWidthOrHeight=stacked ? 0f : .5f;
    }

    private void OnDestroy()
    {
        if(circleSprite!=null)
        {
            var texture=circleSprite.texture;
            Destroy(circleSprite); Destroy(texture);
        }
    }

    private Sprite MakeCircle()
    {
        const int size=64;
        var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);
        var pixels=new Color32[size*size];
        for(int y=0;y<size;y++) for(int x=0;x<size;x++)
        {
            float dx=x-(size-1)*.5f, dy=y-(size-1)*.5f;
            byte alpha=(byte)(Mathf.Clamp01(size*.5f-Mathf.Sqrt(dx*dx+dy*dy))*255);
            pixels[y*size+x]=new Color32(255,255,255,alpha);
        }
        texture.SetPixels32(pixels); texture.Apply();
        return Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f));
    }

    private RectTransform Rect(Transform parent, float x0, float y0, float x1, float y1, string name)
    {
        var obj = new GameObject(name, typeof(RectTransform));
        var rt = obj.GetComponent<RectTransform>(); rt.SetParent(parent,false);
        rt.anchorMin=new Vector2(x0,y0); rt.anchorMax=new Vector2(x1,y1);
        rt.offsetMin=Vector2.zero; rt.offsetMax=Vector2.zero; return rt;
    }
    private Image Box(Transform parent,float x0,float y0,float x1,float y1,Color c)
    {
        var img=Rect(parent,x0,y0,x1,y1,"Panel").gameObject.AddComponent<Image>(); img.color=c; return img;
    }
    private Text Label(Transform p,float x0,float y0,float x1,float y1,string s,int size,Color c,
        FontStyle style=FontStyle.Normal, TextAnchor align=TextAnchor.MiddleLeft)
    {
        var t=Rect(p,x0,y0,x1,y1,"Label").gameObject.AddComponent<Text>();
        t.font=font; t.text=s; t.fontSize=size; t.fontStyle=style; t.color=c; t.alignment=align;
        t.raycastTarget=false; t.horizontalOverflow=HorizontalWrapMode.Wrap; t.verticalOverflow=VerticalWrapMode.Truncate;
        return t;
    }
    private void Button(Transform p,float x0,float y0,float x1,float y1,string s,Action action,bool selected=false)
    {
        var img=Box(p,x0,y0,x1,y1,selected?teal:inset); img.gameObject.name=s;
        var b=img.gameObject.AddComponent<Button>(); b.targetGraphic=img;
        b.onClick.AddListener(()=>action());
        Label(img.rectTransform,.02f,0,.98f,1,s,17,white,FontStyle.Bold,TextAnchor.MiddleCenter);
    }
    private void Render()
    {
        if(root==null) return;
        activeGates.Clear();
        if(content!=null) { content.gameObject.SetActive(false); Destroy(content.gameObject); }
        content=Rect(root,0,0,1,1,"Workspace");
        Box(content,0,0,1,1,bg).raycastTarget=false;
        if(stacked)
        {
            Label(content,.04f,.955f,.68f,.995f,"MNEMONIC  /  STUDIO",30,white,FontStyle.Bold);
            Button(content,.71f,.955f,.96f,.995f,"Tutorial",()=>OpenTutorial(0));
            Label(content,.04f,.915f,.96f,.95f,"COMPLETED  /  "+CompletedCount()+" / "+scenarios.Length,18,accent,FontStyle.Bold,TextAnchor.MiddleRight);
        }
        else
        {
            Label(content,.025f,.915f,.65f,.985f,"MNEMONIC  /  STUDIO",30,white,FontStyle.Bold);
            Button(content,.67f,.925f,.81f,.98f,"Tutorial",()=>OpenTutorial(0));
            Label(content,.82f,.915f,.975f,.985f,"COMPLETED  /  "+CompletedCount()+" / "+scenarios.Length,18,accent,FontStyle.Bold,TextAnchor.MiddleRight);
        }
        DrawControls();
        bool expanded=view==View.Expanded;
        results=stacked
            ? Box(content,.04f,.055f,.96f,expanded ? .91f : .29f,panel).rectTransform
            : Box(content,.315f,.095f,.975f,expanded ? .90f : .425f,panel).rectTransform;
        DrawResults();
        if(!expanded)
        {
            var upper=stacked
                ? Box(content,.04f,.30f,.96f,.54f,panel).rectTransform
                : Box(content,.315f,.445f,.975f,.90f,panel).rectTransform;
            if(view==View.Intro) DrawIntro(upper);
            else if(view==View.Circuit) DrawCircuit(upper);
            else if(view==View.Scenarios) DrawScenarios(upper);
            else if(view==View.Investigation) DrawInvestigation(upper);
            else DrawTutorial(upper);
        }
        status=stacked
            ? Label(content,.04f,.005f,.96f,.05f,message,18,muted)
            : Label(content,.025f,.015f,.975f,.08f,message,18,muted);
        if(popup!=Popup.None) DrawPopup();
    }
    private void Change(View next) { view=next; Render(); }
    private string TargetString() => Convert.ToString(target,2).PadLeft(qubits,'0');
    private void Changed()
    {
        revision++; message="Settings changed. Run to update results.";
        if(status!=null) status.text=message;
    }
    private void SetQubits(int n)
    {
        if(qubits==n) return;
        Remember(); qubits=n; target=(1<<n)-1; ideal=null; noisy=null; Changed(); Render();
    }
    private void DrawControls()
    {
        var p=Box(content,ControlLeft,ControlBottom,ControlRight,ControlTop,panel).rectTransform;
        Label(p,.06f,.93f,.94f,.99f,"Simulation settings",24,white,FontStyle.Bold);
        Label(p,.06f,.83f,.43f,.91f,"Qubits",18,muted);
        for(int i=2;i<=4;i++)
        {
            int n=i; float x=.46f+(i-2)*.16f;
            Button(p,x,.83f,x+.15f,.91f,i.ToString(),()=>SetQubits(n),qubits==i);
        }
        Label(p,.06f,.73f,.43f,.81f,"Marked state",18,muted);
        Button(p,.46f,.73f,.94f,.81f,TargetString()+"  /  Select",()=>OpenPopup(Popup.Marked));
        Label(p,.06f,.63f,.43f,.71f,"Iterations",18,muted);
        Button(p,.46f,.63f,.60f,.71f,"−",()=>{if(iterations<=1) return; Remember(); iterations--; Changed(); Render();});
        var number=Box(p,.62f,.63f,.78f,.71f,inset);
        Label(number.rectTransform,0,0,1,1,iterations.ToString(),18,white,FontStyle.Bold,TextAnchor.MiddleCenter);
        Button(p,.80f,.63f,.94f,.71f,"+",()=>{if(iterations>=8) return; Remember(); iterations++; Changed(); Render();});
        oneLabel=Label(p,.06f,.52f,.83f,.60f,"",18,white);
        HelpButton(p,.85f,.53f,.94f,.59f,3);
        SliderAt(p,.08f,.47f,.92f,.52f,one,.20f,v=>{Remember("one"); one=v; Changed(); UpdateLabels();});
        twoLabel=Label(p,.06f,.39f,.83f,.47f,"",18,white);
        HelpButton(p,.85f,.40f,.94f,.46f,3);
        SliderAt(p,.08f,.34f,.92f,.39f,two,.20f,v=>{Remember("two"); two=v; Changed(); UpdateLabels();});
        readLabel=Label(p,.06f,.26f,.83f,.34f,"",18,white);
        HelpButton(p,.85f,.27f,.94f,.33f,4);
        SliderAt(p,.08f,.21f,.92f,.26f,read,.20f,v=>{Remember("read"); read=v; Changed(); UpdateLabels();});
        Label(p,.06f,.12f,.43f,.20f,"Shots",18,muted);
        Button(p,.46f,.12f,.94f,.20f,shots[shotIndex]+"  v",()=>OpenPopup(Popup.Shots));
        Button(p,.06f,.025f,.94f,.105f,running?"Running...":"Run simulation",RunSimulation,true);
        UpdateLabels();
    }
    private void OpenPopup(Popup next) { popup=next; Render(); }
    private void ClosePopup() { popup=Popup.None; Render(); }
    private void DrawPopup()
    {
        var shade=Box(content,0,0,1,1,new Color(0,0,0,.45f));
        var dismiss=shade.gameObject.AddComponent<Button>();
        dismiss.transition=Selectable.Transition.None; dismiss.onClick.AddListener(ClosePopup);
        if(popup==Popup.Marked)
        {
            var card=stacked ? Box(content,.06f,.30f,.94f,.72f,panel).rectTransform
                : Box(content,.33f,.23f,.88f,.79f,panel).rectTransform;
            Label(card,.06f,.84f,.76f,.96f,"Select a marked state",23,white,FontStyle.Bold);
            Button(card,.79f,.85f,.94f,.95f,"Close",ClosePopup);
            int count=1<<qubits, cols=4, rows=(count+cols-1)/cols;
            for(int i=0;i<count;i++)
            {
                int value=i, col=i%cols, row=i/cols;
                float x=.06f+col*.225f, y=.50f+rows*.085f-row*.17f;
                string bits=Convert.ToString(i,2).PadLeft(qubits,'0');
                Button(card,x,y-.14f,x+.20f,y,bits,()=>{if(target!=value) { Remember(); target=value; Changed(); } ClosePopup();},target==i);
            }
        }
        else if(popup==Popup.Cause)
        {
            var card=stacked ? Box(content,.06f,.29f,.94f,.75f,panel).rectTransform
                : Box(content,.33f,.18f,.91f,.82f,panel).rectTransform;
            Label(card,.06f,.85f,.76f,.96f,"Choose the cause",23,white,FontStyle.Bold);
            Button(card,.79f,.85f,.94f,.95f,"Close",ClosePopup);
            for(int i=0;i<causes.Length;i++)
            {
                int index=i, col=i%2, row=i/2;
                float x=.06f+col*.45f, y=.78f-row*.18f;
                Button(card,x,y-.15f,x+.42f,y,causes[i],()=>{
                    if(answer!=index) { Remember(); answer=index; }
                    ClosePopup();
                },answer==i);
            }
        }
        else if(popup==Popup.Shots)
        {
            float width=ControlRight-ControlLeft, height=ControlTop-ControlBottom;
            float left=ControlLeft+width*.46f, right=ControlLeft+width*.94f;
            float bottom=ControlBottom+height*.20f+.002f;
            var menu=Box(content,left,bottom,right,bottom+height*.24f,panel).rectTransform;
            for(int i=0;i<shots.Length;i++)
            {
                int index=i; float y=.97f-i*.245f;
                Button(menu,.04f,y-.22f,.96f,y,shots[i].ToString(),()=>{if(shotIndex!=index) { Remember(); shotIndex=index; Changed(); } ClosePopup();},shotIndex==i);
            }
        }
    }
    private void UpdateLabels()
    {
        oneLabel.text="One-qubit noise  "+Pct(one); twoLabel.text="Two-qubit noise  "+Pct(two);
        readLabel.text="Readout error  "+Pct(read);
    }
    private static string Pct(float p) => p.ToString("P1",CultureInfo.InvariantCulture);
    private void HelpButton(Transform p,float x0,float y0,float x1,float y1,int index)
    {
        var img=Box(p,x0,y0,x1,y1,teal);
        img.sprite=circleSprite; img.preserveAspect=true;
        var b=img.gameObject.AddComponent<Button>(); b.targetGraphic=img;
        b.onClick.AddListener(()=>OpenTutorial(index));
        Label(img.rectTransform,0,0,1,1,"?",14,white,FontStyle.Bold,TextAnchor.MiddleCenter);
    }
    private void SliderAt(Transform p,float x0,float y0,float x1,float y1,float value,float max,Action<float> change)
    {
        var rt=Rect(p,x0,y0,x1,y1,"Noise slider");
        var track=Box(rt,0,.4f,1,.6f,inset);
        var fill=Box(rt,0,.4f,1,.6f,accent);
        var handle=Box(rt,0,.15f,0,.85f,white);
        handle.rectTransform.sizeDelta=new Vector2(16,0);
        var slider=rt.gameObject.AddComponent<Slider>();
        slider.targetGraphic=handle; slider.fillRect=fill.rectTransform; slider.handleRect=handle.rectTransform;
        slider.minValue=0; slider.maxValue=max; slider.value=value;
        slider.onValueChanged.AddListener(v=>change(v));
    }
    private void DrawCircuit(Transform p)
    {
        Label(p,.035f,.88f,.75f,.98f,"Grover circuit  /  stage view",25,white,FontStyle.Bold);
        HelpButton(p,.91f,.87f,.96f,.99f,7);
        for(int q=0;q<qubits;q++)
        {
            float y=.78f-q*(.29f/Mathf.Max(1,qubits-1));
            Label(p,.035f,y-.04f,.12f,y+.04f,"q"+q,16,muted);
            Box(p,.13f,y-.004f,.96f,y+.004f,muted).raycastTarget=false;
        }
        for(int g=0;g<4;g++)
        {
            float x=.24f+g*.20f;
            string name=g==0?"H":g==1?"O":g==2?"D":"M";
            if(g==1 || g==2)
            {
                var block=Box(p,x-.043f,.45f,x+.043f,.82f,g==stage?teal:inset);
                Label(block.rectTransform,0,0,1,1,name,16,white,FontStyle.Bold,TextAnchor.MiddleCenter);
                if(g==stage) activeGates.Add(block);
            }
            else for(int q=0;q<qubits;q++)
            {
                float y=.78f-q*(.29f/Mathf.Max(1,qubits-1));
                var gate=Box(p,x-.043f,y-.036f,x+.043f,y+.036f,g==stage?teal:inset);
                Label(gate.rectTransform,0,0,1,1,name,16,white,FontStyle.Bold,TextAnchor.MiddleCenter);
                if(g==stage) activeGates.Add(gate);
            }
        }
        gateStart=Time.unscaledTime;
        Label(p,.035f,.33f,.96f,.43f,(stage+1)+" / 4   "+stages[stage]+"    |    (O then D) x "+iterations,20,accent,FontStyle.Bold);
        Label(p,.035f,.15f,.96f,.33f,stageInfo[stage],19,white);
        Button(p,.035f,.035f,.22f,.14f,"Previous",()=>{stage=Mathf.Max(0,stage-1); Render();});
        bool exit=stage==3 && visited==15;
        Button(p,.24f,.035f,.45f,.14f,exit?"Exit circuit":"Next",()=>{
            if(exit) Change(activeScenario>=0 && !solved?View.Investigation:View.Scenarios);
            else {stage=Mathf.Min(3,stage+1); visited|=1<<stage; Render();}
        },true);
        Button(p,.47f,.035f,.67f,.14f,"Scenarios",()=>Change(activeScenario>=0&&!solved?View.Investigation:View.Scenarios));
        Button(p,.69f,.035f,.96f,.14f,"Expand results",()=>Change(View.Expanded));
    }
    private void Update()
    {
        if(root!=null && IsPortraitLayout()!=stacked)
        {
            SetLayoutMode(IsPortraitLayout()); Render();
        }
        if(view!=View.Circuit) return;
        float t=Mathf.Clamp01((Time.unscaledTime-gateStart)/.45f);
        if(t>=1) return;
        float eased=t*t*(3-2*t);
        foreach(var gate in activeGates) if(gate!=null) gate.color=Color.Lerp(inset,teal,eased);
    }
    private void DrawScenarios(Transform p)
    {
        var s=scenarios[selectedScenario];
        Label(p,.035f,.87f,.95f,.98f,"Investigations  /  "+(selectedScenario+1)+" of "+scenarios.Length+"    •    "+CompletedCount()+" completed",24,white,FontStyle.Bold);
        Label(p,.035f,.70f,.95f,.86f,s.title+(completed[selectedScenario]?"  ·  Completed":""),22,accent,FontStyle.Bold);
        Label(p,.035f,.30f,.95f,.69f,s.story,21,white);
        Button(p,.035f,.05f,.19f,.22f,"Previous",()=>{selectedScenario=(selectedScenario+scenarios.Length-1)%scenarios.Length; Render();});
        Button(p,.21f,.05f,.36f,.22f,"Next",()=>{selectedScenario=(selectedScenario+1)%scenarios.Length; Render();});
        Button(p,.39f,.05f,.65f,.22f,"Start investigation",StartScenario,true);
        Button(p,.68f,.05f,.96f,.22f,activeScenario>=0&&!solved?"Resume case":"Grover circuit",()=>Change(activeScenario>=0&&!solved?View.Investigation:View.Circuit));
    }
    private void StartScenario()
    {
        if(running) return;
        history.Clear(); lastEditKey=null;
        LoadScenario(selectedScenario);
    }
    private void LoadScenario(int index)
    {
        activeScenario=index; var s=scenarios[activeScenario];
        qubits=s.qubits; target=s.startTarget<0?(1<<qubits)-1:s.startTarget; iterations=s.iterations;
        one=s.one; two=s.two; read=s.read; shotIndex=Array.IndexOf(shots,s.shots);
        hint=0; answer=-1; solved=false; revealed=false; ideal=null; noisy=null; resultRevision=-1;
        Changed(); message="Investigation started. Run experiments and submit a conclusion.";
        Change(View.Investigation);
    }
    private void RevealAnswer()
    {
        if(activeScenario<0 || running) return;
        Remember();
        var s=scenarios[activeScenario];
        qubits=s.qubits; target=s.startTarget<0?(1<<qubits)-1:s.startTarget; iterations=s.iterations;
        shotIndex=Array.IndexOf(shots,s.shots); one=s.one; two=s.two; read=s.read;
        switch(activeScenario)
        {
            case 0: two=.02f; break;
            case 1: iterations=2; break;
            case 2: read=.02f; break;
            case 3: shotIndex=Array.IndexOf(shots,4096); break;
            case 4: target=2; break;
            case 5: qubits=4; target=10; iterations=3; break;
            case 6: one=.005f; break;
            case 7: two=.002f; break;
            case 8: read=.005f; break;
            case 9: iterations=3; break;
        }
        answer=Array.IndexOf(causes,s.answer); revealed=true; solved=false;
        ideal=null; noisy=null; resultRevision=-1; Changed();
        message="Answer revealed and settings applied. Run the simulation to verify, then submit.";
        Render();
    }
    private void ResetCase()
    {
        if(activeScenario<0 || running) return;
        Remember(); LoadScenario(activeScenario);
    }
    private void DrawInvestigation(Transform p)
    {
        if(activeScenario<0) { DrawScenarios(p); return; }
        var s=scenarios[activeScenario];
        Label(p,.035f,.88f,.76f,.98f,s.title,24,white,FontStyle.Bold);
        Button(p,.79f,.89f,.96f,.97f,"Circuit",()=>Change(View.Circuit));
        Label(p,.035f,.64f,.96f,.87f,s.story,19,white);
        string guidance=revealed || solved ? s.solution : hint==0 ? "Investigate the settings and compare the outcomes." : s.hints[hint-1];
        Label(p,.035f,.40f,.96f,.63f,guidance,18,revealed||solved?accent:muted);
        if(solved)
        {
            Button(p,.035f,.08f,.38f,.28f,"Finish investigation",()=>{activeScenario=-1; solved=false; history.Clear(); Change(View.Scenarios);},true);
            Button(p,.41f,.08f,.62f,.28f,"Undo",UndoCase);
            return;
        }
        Button(p,.035f,.23f,.48f,.38f,answer<0?"Choose cause":causes[answer],()=>OpenPopup(Popup.Cause));
        if(hint<4)
            Button(p,.51f,.23f,.75f,.38f,"Hint "+hint+" / 4",()=>{Remember(); hint++; Render();});
        else
            Button(p,.51f,.23f,.78f,.38f,revealed?"Reapply answer":"Reveal answer",RevealAnswer,true);
        Button(p,.80f,.23f,.96f,.38f,"Undo",UndoCase);
        Button(p,.035f,.04f,.33f,.19f,"Submit conclusion",Submit,true);
        Button(p,.35f,.04f,.62f,.19f,"Scenarios",()=>Change(View.Scenarios));
        Button(p,.64f,.04f,.96f,.19f,"Reset case",ResetCase);
    }
    private void Submit()
    {
        if(activeScenario<0) return;
        var s=scenarios[activeScenario];
        if(noisy==null || resultRevision!=revision) message="Run the simulation with your current settings first.";
        else if(answer<0 || causes[answer]!=s.answer) message="The selected cause does not match this investigation. Review the evidence or use a hint.";
        else if(!s.meets(this,noisy[target])) message="The cause is correct. Adjust the settings to meet the objective and run again.";
        else { Remember(); solved=true; SaveCompletion(activeScenario,true); message="Investigation complete. "+s.title; Render(); return; }
        status.text=message;
    }
    private void DrawIntro(Transform p)
    {
        Label(p,.035f,.87f,.96f,.98f,"Getting started  /  "+(introPage+1)+" of "+topics.Length,24,white,FontStyle.Bold);
        Label(p,.035f,.69f,.96f,.85f,topics[introPage],22,accent,FontStyle.Bold);
        Label(p,.035f,.24f,.96f,.68f,introLessons[introPage],21,white);
        Button(p,.035f,.05f,.22f,.20f,"Previous",()=>{introPage=Mathf.Max(0,introPage-1); Render();});
        bool last=introPage==topics.Length-1;
        Button(p,.24f,.05f,.46f,.20f,last?"Open lab":"Next",()=>{
            if(last) FinishIntro(); else { introPage++; Render(); }
        },true);
        Button(p,.69f,.05f,.96f,.20f,"Skip introduction",FinishIntro);
    }
    private void FinishIntro()
    {
        PlayerPrefs.SetInt(IntroKey,1); PlayerPrefs.Save();
        introPage=0; Change(introReturn);
    }
    private void OpenTutorial(int index)
    {
        if(view!=View.Tutorial) tutorialReturn=view;
        topic=index; Change(View.Tutorial);
    }
    private void ReplayIntro()
    {
        introReturn=View.Tutorial; introPage=0; Change(View.Intro);
    }
    private void DrawTutorial(Transform p)
    {
        Label(p,.035f,.88f,.72f,.98f,"Lab tutorial  /  "+(topic+1)+" of "+topics.Length,24,white,FontStyle.Bold);
        Button(p,.75f,.89f,.96f,.97f,"Replay intro",ReplayIntro);
        Label(p,.035f,.70f,.96f,.86f,topics[topic],22,accent,FontStyle.Bold);
        Label(p,.035f,.25f,.96f,.69f,lessons[topic],21,white);
        Button(p,.035f,.05f,.22f,.20f,"Previous",()=>{topic=(topic+topics.Length-1)%topics.Length; Render();});
        Button(p,.24f,.05f,.42f,.20f,"Next",()=>{topic=(topic+1)%topics.Length; Render();});
        Button(p,.69f,.05f,.96f,.20f,"Back to lab",()=>Change(tutorialReturn),true);
    }
    private void DrawResults()
    {
        // Reserve space in canvas units so the title cannot be squeezed by the chart.
        var header=Rect(results,0,1,1,1,"Outcomes heading");
        header.pivot=new Vector2(.5f,1);
        header.sizeDelta=new Vector2(0,82);
        header.anchoredPosition=Vector2.zero;
        Label(header,.035f,.47f,.47f,.98f,
            noisy!=null && resultRevision!=revision ? "Previous Simulation Outcomes" : "Simulation Outcomes",
            23,white,FontStyle.Bold);
        HelpButton(header,.48f,.50f,.53f,.95f,6);
        int count=1<<qubits, columns=count>8?2:1, rows=count/columns;
        for(int col=0;col<columns;col++)
        {
            float x=columns==1?0:col*.49f, width=columns==1?1:.49f;
            int size=columns==1?17:12;
            Label(header,x+.59f*width,.02f,x+.77f*width,.43f,"No noise",size,blue,FontStyle.Bold,TextAnchor.MiddleRight);
            Label(header,x+.78f*width,.02f,x+.98f*width,.43f,"With noise",size,accent,FontStyle.Bold,TextAnchor.MiddleRight);
        }
        if(view==View.Expanded) Button(results,.035f,.02f,.26f,.09f,"Grover circuit",()=>Change(View.Circuit));
        if(view==View.Expanded) Button(results,.76f,.02f,.96f,.09f,activeScenario>=0&&!solved?"Resume case":"Scenarios",()=>Change(activeScenario>=0&&!solved?View.Investigation:View.Scenarios));
        var body=Rect(results,0,0,1,1,"Outcome rows");
        body.offsetMin=new Vector2(0,view==View.Expanded?65:8);
        body.offsetMax=new Vector2(0,-84);
        for(int i=0;i<count;i++)
        {
            int col=i/rows, row=i%rows;
            float x=columns==1?0:col*.49f, width=columns==1?1:.49f;
            float top=1f-row/(float)rows, bottom=top-.88f/rows;
            string state=Convert.ToString(i,2).PadLeft(qubits,'0');
            Label(body,x+.035f*width,bottom,x+.14f*width,top,state,columns==1?18:14,white);
            Box(body,x+.16f*width,bottom+.18f*(top-bottom),x+.59f*width,top-.12f*(top-bottom),inset);
            float a=ideal!=null && i<ideal.Length?ideal[i]:0, b=noisy!=null && i<noisy.Length?noisy[i]:0;
            float mid=(top+bottom)/2;
            if(a>0) Box(body,x+.16f*width,mid,x+(.16f+.43f*a)*width,top-.12f*(top-bottom),blue);
            if(b>0) Box(body,x+.16f*width,bottom+.18f*(top-bottom),x+(.16f+.43f*b)*width,mid,accent);
            int size=columns==1?17:13;
            Label(body,x+.60f*width,bottom,x+.77f*width,top,ideal==null?"—":Pct(a),size,blue,FontStyle.Normal,TextAnchor.MiddleRight);
            Label(body,x+.78f*width,bottom,x+.98f*width,top,noisy==null?"—":Pct(b),size,accent,FontStyle.Normal,TextAnchor.MiddleRight);
        }
    }
    private void RunSimulation()
    {
        if(running) return;
#if UNITY_EDITOR_OSX
        var studio=Directory.GetParent(Application.dataPath);
        string backend=Path.Combine(studio.Parent.FullName,"Backend");
        string python=Path.Combine(backend,".venv","bin","python");
        if(!File.Exists(python))
        {
            message="Python environment missing. Create Backend/.venv and install requirements.txt.";
            status.text=message; return;
        }
        string marked=TargetString(); int request=revision, count=shots[shotIndex], reps=iterations;
        float a=one,b=two,c=read;
        running=true; message="Running Qiskit simulation..."; Render();
        var task=Task.Run(()=>RunPython(python,backend,marked,count,reps,a,b,c));
        StartCoroutine(Receive(task,request));
#else
        message="This preview runs Qiskit from the macOS Unity Editor."; status.text=message;
#endif
    }
#if UNITY_EDITOR_OSX
    private static string RunPython(string python,string backend,string target,int shots,int iterations,float a,float b,float c)
    {
        var culture=CultureInfo.InvariantCulture;
        var info=new System.Diagnostics.ProcessStartInfo {
            FileName=python, WorkingDirectory=backend, UseShellExecute=false,
            RedirectStandardOutput=true, RedirectStandardError=true, CreateNoWindow=true,
            Arguments="-m Core_Mechanics --target "+target+" --shots "+shots.ToString(culture)
                +" --iterations "+iterations.ToString(culture)
                +" --one-qubit-error "+a.ToString("R",culture)
                +" --two-qubit-error "+b.ToString("R",culture)
                +" --readout-error "+c.ToString("R",culture)
        };
        using(var process=new System.Diagnostics.Process { StartInfo=info })
        {
            process.Start();
            var output=process.StandardOutput.ReadToEndAsync();
            var errors=process.StandardError.ReadToEndAsync();
            if(!process.WaitForExit(120000)) { process.Kill(); throw new Exception("Simulation timed out."); }
            Task.WaitAll(output,errors);
            if(process.ExitCode!=0) throw new Exception(errors.Result.Trim());
            return output.Result;
        }
    }
#endif
    private IEnumerator Receive(Task<string> task,int request)
    {
        while(!task.IsCompleted) yield return null;
        running=false;
        if(task.IsFaulted)
        {
            message="Simulation failed. Check the Console for details.";
            Debug.LogError(task.Exception.GetBaseException()); Render(); yield break;
        }
        if(request!=revision) { message="Settings changed during the run. Run again."; Render(); yield break; }
        SimulationResult data=null;
        try { data=JsonUtility.FromJson<SimulationResult>(task.Result); }
        catch(Exception ex) { Debug.LogError(ex); }
        if(data?.ideal?.probability_values==null || data?.noisy?.probability_values==null
            || data.ideal.probability_values.Length!=(1<<qubits) || data.noisy.probability_values.Length!=(1<<qubits))
        { message="Could not read the simulation result."; Render(); yield break; }
        ideal=data.ideal.probability_values; noisy=data.noisy.probability_values;
        resultRevision=request; message="Complete. Target "+TargetString()+"  /  "+shots[shotIndex]+" shots per simulation.";
        Render();
    }
}
