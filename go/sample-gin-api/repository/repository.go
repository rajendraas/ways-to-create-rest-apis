package repository

import (
	"github.com/rajendrasatpute/ways-to-create-rest-apis/go/sample-gin-api/model"
	"gorm.io/gorm"
)

type Repository interface {
	FindCity(cityName string) (*model.City, error)
	AddCity(city model.City) error
	UpdateCity(city model.City) error
	DeleteCity(city *model.City) error
}

type repository struct {
	connection *gorm.DB
}

func New(connection *gorm.DB) Repository {
	return &repository{connection: connection}
}

func (db *repository) FindCity(cityName string) (*model.City, error) {
	var city model.City
	result := db.connection.First(&city, "city = ?", cityName)
	if result.Error != nil {
		return nil, result.Error
	}

	return &city, nil
}

func (db *repository) AddCity(city model.City) error {
	result := db.connection.Create(&city)
	return result.Error
}

func (db *repository) UpdateCity(city model.City) error {
	result := db.connection.Model(&model.City{}).Where("city = ?", city.CityName).Updates(map[string]interface{}{"lat": city.Latitude, "lng": city.Longitude})
	return result.Error
}

func (db *repository) DeleteCity(city *model.City) error {
	result := db.connection.Delete(city)
	return result.Error
}
