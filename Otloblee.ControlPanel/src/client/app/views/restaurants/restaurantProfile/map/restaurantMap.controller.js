(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('restaurantMap', restaurantMap);

    restaurantMap.$inject = ['$filter', 'common', '$stateParams', 'growlService', 'restaurantsService', 'askDialog', '$geolocation'];

    function restaurantMap($filter, common, $stateParams, growlService, restaurantsService, askDialog, $geolocation) {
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
        vm.getLocation = getLocation;
      
        activate();

        function activate() {
            vm.restaurantInfo = restaurantsService.resturantInfo.getById($stateParams.id);
        }

        function getLocation() {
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
