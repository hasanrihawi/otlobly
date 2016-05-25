(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('restaurantsController', restaurantsController);

    restaurantsController.$inject = ['$filter', 'common', '$stateParams', 'restaurantsService', 'askDialog', 'ngDialog'];

    function restaurantsController($filter, common, $stateParams, restaurantsService, askDialog, ngDialog) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.item = {};
        var data;
        vm.changeStatus = changeStatus;
        vm.addNewRestaurant = addNewRestaurant;
    
        function addNewRestaurant() {
            ngDialog.open({
                template: 'app/views/restaurants/addNewRestaurant/addNewRestaurant.html',
                controller: 'addNewRestaurantController',
                controllerAs: 'vm',
                className: 'ngdialog-theme-default'
            });
        }
        activate();

        function activate() {
             restaurantsService.getAll().then(function (results) {
                 vm.restaurants = results;
            });
             vm.map = { center: { latitude: '39.441', longitude: '40.54'}, zoom: 8 };

             vm.marker = {
                 id: 0,
                 coords: {
                     latitude: vm.restaurantInfo.gpsLat,
                     longitude: vm.restaurantInfo.gpsLng
                 },
                 options: { draggable: true },
                 events: {
                     dragend: function (marker, eventName, args) {
                         vm.changedHappen = true;
                         vm.marker.options = {
                             draggable: true,
                             labelContent: "موقع المطعم",
                             labelAnchor: "0 0",
                             labelClass: "marker-labels"
                         };
                     }
                 }
             };
         });
        }


     

   
 

      


    }
})();
