using UnityEngine;

public class FadeRemoveBehaviour : StateMachineBehaviour

{
    // quando il tempo arriva a 0 rimuove l'oggetto dalla scena 
    [SerializeField]
    public float fadeTime = 0.5f;
    private float timeElapsed = 0;
    //per modificare il colore della sprite
    SpriteRenderer spriteR;

    GameObject objToRmv;

    // prendiamo il colore inziale
    Color startColor;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timeElapsed = 0;
        spriteR = animator.GetComponent<SpriteRenderer>();
        startColor = spriteR.color;
        objToRmv = animator.gameObject; // in alternativa si può scrivere animator.GetComponent<GameObject>();

    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timeElapsed += Time.deltaTime;

        float newalpha = startColor.a * (1 - timeElapsed / fadeTime); // se il valore scende sotto 1 inizia
        //ad ogni update vogliamo aggiornare il  colore rimuovendo la tonalità passo dopo passo (alfa)
        spriteR.color = new Color(startColor.r, startColor.g, startColor.b, newalpha);
        if (timeElapsed > fadeTime)
        {
            Destroy(objToRmv);

        }


    }
}
