(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('restaurantProfileController', restaurantProfileController);

    restaurantProfileController.$inject = ['$filter', 'common', '$stateParams', 'growlService', 'restaurantsService', 'askDialog', '$geolocation'];

    function restaurantProfileController($filter, common, $stateParams, growlService, restaurantsService, askDialog, $geolocation) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.restaurantInfo = {};
        vm.map = { center: { latitude: 45, longitude: -73 }, zoom: 8 };
        vm.marker = {
            id: 0,
            coords: {
                latitude: 40.1451,
                longitude: -99.6680
            },
            options: { draggable: true },
            events: {
                dragend: function (marker, eventName, args) {
                    console.log('marker dragend');
                    var lat = marker.getPosition().lat();
                    var lon = marker.getPosition().lng();
                    console.log(lat);
                    console.log(lon);

                    vm.marker.options = {
                        draggable: true,
                        labelContent: "lat: " + vm.marker.coords.latitude + ' ' + 'lon: ' + vm.marker.coords.longitude,
                        labelAnchor: "100 0",
                        labelClass: "marker-labels"
                    };
                }
            }
        };
        //User
        vm.profileSummary = "Sed eu est vulputate, fringilla ligula ac, maximus arcu. Donec sed felis vel magna mattis ornare ut non turpis. Sed id arcu elit. Sed nec sagittis tortor. Mauris ante urna, ornare sit amet mollis eu, aliquet ac ligula. Nullam dolor metus, suscipit ac imperdiet nec, consectetur sed ex. Sed cursus porttitor leo.";


        vm.getLocation = getLocation;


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

        function getLocation() {
            console.log('123321');

            $geolocation.getCurrentPosition({
                timeout: 60000
            }).then(function (position) {
                vm.myPosition = position.coords.latitude;
                vm.map = {
                    center:
                        { latitude: position.coords.latitude, longitude: position.coords.longitude }
                    , zoom: 15
                };
                vm.marker.coords.latitude = position.coords.latitude;
                vm.marker.coords.longitude = position.coords.longitude;
            });
            
         
        }

    }
})();
