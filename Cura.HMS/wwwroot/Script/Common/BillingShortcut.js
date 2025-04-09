function doc_keyUp(e) {
    // this would test for whichever key is 40 (down arrow) and the ctrl key at the same time
    if (e.shiftKey && e.code === 'KeyO') {
        window.location.href = "/OPDBillData/create/";
    }
    else if (e.shiftKey && e.code === 'KeyS') {
        window.location.href = "/SonographyData/create/";
    }
    else if (e.shiftKey && e.code === 'KeyI') {
        window.location.href = "/DashboardReception/LabBilling/";
    }
    else if (e.shiftKey && e.code === 'KeyA') {
        window.location.href = "/AmbulanceData/create/";
    }
    else if (e.shiftKey && e.code === 'KeyW') {
        window.location.href = "/AdmitPatient/CreateInPatient/";
    }
    else if (e.shiftKey && e.code === 'KeyX') {
        window.location.href = "/XrayBillData/create/";
    }
    else if (e.shiftKey && e.code === 'KeyE') {
        window.location.href = "/EcgBillData/create/";
    }
    else if (e.shiftKey && e.code === 'KeyB') {
        window.location.href = "/BloodBankBillData/create/";
    }
    else if (e.shiftKey && e.code === 'KeyP') {
        window.location.href = "/PhysiotherapyBillData/create/";
    }
    else if (e.shiftKey && e.code === 'KeyD') {
        window.location.href = "/DentalBillData/create/";
    }
    else if (e.shiftKey && e.code === 'KeyM') {
        window.location.href = "/MortuaryBillData/create/";
    }
    else if (e.shiftKey && e.code === 'KeyY') {
        window.location.href = "/EchoBillData/create/";
    }
    else if (e.shiftKey && e.code === 'KeyR') {
        window.location.href = "/AdmitPatient/ReceiveAdvance/";
    }

}
// register the handler 
document.addEventListener('keyup', doc_keyUp, false);
