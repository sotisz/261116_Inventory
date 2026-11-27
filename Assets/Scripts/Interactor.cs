//==============================================================================
using UnityEngine;
//==============================================================================
//  상호 작용 대상 인터페이스..
//  -   Interactor와 상호 작용하기 위한 오브젝트는
//      이 인터페이스를 상속 받아서 Interact()를 재정의 해야 함..
public interface IInteractable
{
    public void Interact();
}
//==============================================================================
//  상호 작용 클래스..
public class Interactor : MonoBehaviour
{
    //-------------------------------
    [SerializeField,Header("상호 작용 가능한 범위") ] float _interactRange = 3f;

    [SerializeField, Header("상호 작용 범위에 도달하면 표시될 UI")] GameObject _interactUI;

    //  상호작용할 대상..
    IInteractable _currentInteractable;
    //-------------------------------
    private void Awake() { _interactUI.SetActive(false); }

    private void Update()
    {
        //  상호 작용대상 탐지..
        Detect_Interactable();

        //  상호 작용할 대상을 발견하고
        //  E 버튼을 눌렀다면 상호 작용 처리..
        if (_currentInteractable != null && Input.GetMouseButtonDown(1))
            _currentInteractable.Interact();
    }
    //-------------------------------
    //  상호 작용할 대상 탐지..
    void Detect_Interactable()
    {
        //  카메라 전방으로 탐지..
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if( Physics.Raycast( ray, out RaycastHit hitInfo, _interactRange ))
        {
            //  IInteractable 참조 시도..
            if ( hitInfo.collider.TryGetComponent<IInteractable>( out IInteractable interactable ) )
            {
                //  현재 탐지된 상호 작용 대상 참조..
                _currentInteractable = interactable;

                //  상호 작용 UI 표시..
                _interactUI.SetActive(true);

                //  처리 종료..
                return;

            }// if ( hitInfo.collider.TryGetComponent<IInteractable>( out IInteractable interactable ) )

        }// if( Physics.Raycast( ray, out RaycastHit hitInfo, _interactRange ))

        //  현재 탐지된 상호 작용 대상 초기화..
        _currentInteractable = null;

        //  상호 작용 UI 표시 끄기..
        _interactUI.SetActive(false);

    }// void Detect_Interactable()
    //-------------------------------

}//	public class Interactor : MonoBehaviour
 //==============================================================================