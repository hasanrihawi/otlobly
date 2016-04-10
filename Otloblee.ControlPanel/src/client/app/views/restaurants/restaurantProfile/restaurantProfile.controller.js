(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('restaurantProfileController', restaurantProfileController);

    restaurantProfileController.$inject = ['$filter', 'common', '$stateParams', 'growlService', 'restaurantsService', 'askDialog'];

    function restaurantProfileController($filter, common, $stateParams, growlService, restaurantsService, askDialog) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.restaurantInfo = {};

        //User
        vm.profileSummary = "Sed eu est vulputate, fringilla ligula ac, maximus arcu. Donec sed felis vel magna mattis ornare ut non turpis. Sed id arcu elit. Sed nec sagittis tortor. Mauris ante urna, ornare sit amet mollis eu, aliquet ac ligula. Nullam dolor metus, suscipit ac imperdiet nec, consectetur sed ex. Sed cursus porttitor leo.";
      
        vm.fullName = "Mallinda Hollaway";
        vm.gender = "female";
        vm.birthDay = "23/06/1988";
        vm.martialStatus = "Single";
        vm.mobileNumber = "00971123456789";
        vm.emailAddress = "malinda.h@gmail.com";
        vm.twitter = "@malinda";
        vm.twitterUrl = "twitter.com/malinda";
        vm.skype = "malinda.hollaway";
        vm.addressSuite = "44-46 Morningside Road";
        vm.addressCity = "Edinburgh";
        vm.addressCountry = "Scotland";
        vm.edit = {};
        //Edit
        vm.editSummary = 0;
        vm.editInfo = 0;
        vm.editContact = 0;
        vm.editRules = 0;
        vm.showEdit = function (section) {
            if (section === 'editInfo') {
                vm.edit = angular.copy(vm.restaurantInfo);
                vm.editInfo = 1;
            }
            if (section === 'editRules') {
                vm.edit = angular.copy(vm.restaurantInfo);
                vm.editRules = 1;
            }
            if (section === 'editContact') {
                vm.edit = angular.copy(vm.restaurantInfo);
                vm.editContact = 1;
            }
        }
        vm.submit = function (item, message, edit) {
            console.log(edit);
            if (item === 'profileSummary') {
                vm.editSummary = 0;
            }

            if (item === 'profileInfo') {
                vm.editInfo = 0;
            }

            if (item === 'profileContact') {
                vm.editContact = 0;
            }
            if (item === 'rules') {
                vm.editRules = 0;
            }
            vm.restaurantInfo = angular.copy(vm.edit);
            vm.edit = {};
            growlService.growl(message + ' has updated Successfully!', 'inverse');
        }

        activate();

        function activate() {
            vm.restaurantInfo =  restaurantsService.getById($stateParams.id);
        }


    }
})();
