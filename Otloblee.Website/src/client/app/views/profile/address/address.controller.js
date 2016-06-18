(function() {
'use strict';

    angular
        .module('app.views')
        .controller('myAddressController', myAddressController);

    myAddressController.$inject = ['profileService'];
    function myAddressController(profileService) {
        var vm = this;
        vm.editData=false;
vm.submit = submit;
        activate();
  vm.user = null;
        ////////////////

        function activate() {

profileService.getMyInfo().then(function(result){
    vm.user = result;
});
        }

        function submit(user){

        vm.editData=false;

        }
    }
})();