(function () {
    'use strict';

    angular
        .module('app.views')
        .factory('restaurantsService', restaurantsService);

    restaurantsService.$inject = ['$http', '$location', 'common', 'exception'];
    /* @ngInject */
    function restaurantsService($http, $location, common, exception) {
        var logger = common.logger;
        var veiwResturantsNumber
        var localRestaurantInfo = null;
        var localMenusCategorise = null;
        var localAllRestaurants = null;
        var bill = {
            total: 0,
            subTotal: 0,
            deliveryFees: 0,
            orders: []
        };
        var localMenus = null;
        var currentLocation = null;
        var selectedResturantId;
        var service = {
            getAll: getAllRestaurants,
            getLocation: getLocation,
            setLocation: setLocation,
            getById: getLocalRestaurantInfo,
            submitOrder: submitOrder,
            bill:{
                    get:getBill,
                    set:setBill
            },
            Menus: {
                getById: getLocalRestaurantInfo
            },
                    
            general: {
                countries: getCountries,
                foodTypes: getFoodTypes,
                resturantTypes: getRestaurantTypes
            }
        };

        return service;



        function getLang() {
            return 'Ar';
        }

        function getBill(){
                return bill;
            }
        function setBill(newBill){
                   bill = newBill;
                }

        function submitOrder(restaurantInfo) {
          return $http.post('api/Restaurant/Add', {
                nameArabic: restaurantInfo.nameArabic,
                  nameEnglish: restaurantInfo.nameEnglish,
                  country: restaurantInfo.country,
                  phoneNumber1: restaurantInfo.phoneNumber1,
                  email: restaurantInfo.email,
                  feesPaymentType: restaurantInfo.feesPaymentType,
                  fees: restaurantInfo.fees,
                  startWorkTime: '08:00',
                  endWorkTime: '23:59'
            })
                  .then(addNewRestaurantComplete)
                  .catch(function (message) {
                      exception.catcher('XHR Failed for add new restaurant')(message);
                  });

            function addNewRestaurantComplete(data, status, headers, config) {
                console.log(data);
                return data.data;

            }

        }            
        function getLocation() {
            if (currentLocation == null) {
                return null;
            }
            return currentLocation;
        }

        function setLocation(lat, lng) {
            currentLocation = lng + "," + lat;
        }

        function getLocalRestaurantInfo(id) {
            console.log('----------');
            console.log(id);
            console.log(localMenus);

            if (localAllRestaurants) {
                for (var i = 0; i < localAllRestaurants.length; i++) {
                    if (id === localAllRestaurants[i].id) {
                        return common.$q.when(localAllRestaurants[i]);
                    }
                }
            } else
                return common.$q.when(null);

        }

        function addNewRestaurant(restaurantInfo) {
            return $http.post('api/Restaurant/Add', {
                nameArabic: restaurantInfo.nameArabic,
                nameEnglish: restaurantInfo.nameEnglish,
                country: restaurantInfo.country,
                phoneNumber1: restaurantInfo.phoneNumber1,
                email: restaurantInfo.email,
                feesPaymentType: restaurantInfo.feesPaymentType,
                fees: restaurantInfo.fees,
                startWorkTime: '08:00',
                endWorkTime: '23:59'
            })
                  .then(addNewRestaurantComplete)
                  .catch(function (message) {
                      exception.catcher('XHR Failed for add new restaurant')(message);
                  });

            function addNewRestaurantComplete(data, status, headers, config) {
                console.log(data);
                return data.data;

            }
        }
  

        function getAllRestaurants(forceToUpdate) {
            if (localAllRestaurants && !forceToUpdate) {
                return common.$q.when(localAllRestaurants);
            }
            return $http.get('api/Restaurant/SearchSummary?DisplayCount=10')
         .then(getAllRestaurantsComplete)
         .catch(function (message) {
             exception.catcher('XHR Failed for Getting Restaurants')(message);
         });
            function getAllRestaurantsComplete(data, status, headers, config) {
                localAllRestaurants = data.data.result;
                console.log('------------------222-----------------------------');
                console.log(localAllRestaurants);
                console.log(localMenus);
                console.log(data);
                return data.data.result;
            }
        }

        function getSelectedResturant() {
            console.log(localRestaurantInfo);

            if (localRestaurantInfo) {
                return common.$q.when(localRestaurantInfo);
            }
            return common.$q.when(null);
        }


        function getCountries() {
            return common.$q.when([
                {
                    DisplayName: 'المملكة العربية السعودية',
                    Value: 'المملكة العربية السعودية'
                },
                {
                    DisplayName: 'الامارات العربية',
                    Value: 'الامارات العربية'
                },
             {
                 DisplayName: 'الكويت',
                 Value: 'الكويت'
             },
               {
                   DisplayName: 'تركيا',
                   Value: 'تركيا'
               },
                 {
                     DisplayName: 'مصر',
                     Value: 'مصر'
                 }
            ]);
        }

        function getFoodTypes() {
            return $http.get('api/FoodType/Search?Lng=' + getLang())
    .then(getFoodTypesComplete)
    .catch(function (message) {
        exception.catcher('XHR Failed for get FoodTypes')(message);
    });

            function getFoodTypesComplete(data, status, headers, config) {
                return data.data.result;
            }
        }
        function getRestaurantTypes() {

            return $http.get('api/RestaurantType/Search?Lng=' + getLang())
          .then(RestaurantTypeComplete)
          .catch(function (message) {
              exception.catcher('XHR Failed for get RestaurantType')(message);
          });

            function RestaurantTypeComplete(data, status, headers, config) {

                return data.data.result;
            }


        }

        
    }
})();


