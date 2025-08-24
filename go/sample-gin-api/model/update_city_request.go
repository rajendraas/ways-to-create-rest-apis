package model

type UpdateCityRequest struct {
	Latitude  string `json:"latitude" binding:"required,latitude"`
	Longitude string `json:"longitude" binding:"required,longitude"`
}
