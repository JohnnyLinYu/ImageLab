#pragma once
#include <cstdint>

class imageData
{
public:
	uint8_t* data;
	int width;
	int height;
	int stride;
	int bytePerPixel;
public:
	imageData(int width, int height, int bytePerPixel);
};