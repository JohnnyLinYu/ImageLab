#include "pch.h"
#include "PointOperation.h"

void pointOperation::GainOffset(imageData& img, float gain, int offset)
{
	uint8_t* data = img.data;
	int width = img.width;
	int height= img.height;
	int stride = img.stride;

	for (int h = 0; h < height; h++)
	{
		uint8_t* rowPtr = data + h * stride;
		for (int w = 0; w < width; w++)
		{
			float val = rowPtr[w] * gain + offset;
			rowPtr[w] = static_cast<uint8_t>(max(0.0f, min(255.0f, val)));
		}
	}
}

void pointOperation::GetChannel(const imageData& src, imageData& dst, int channel)
{
	
}