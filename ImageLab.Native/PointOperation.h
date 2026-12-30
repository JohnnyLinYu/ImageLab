#pragma once
class pointOperation
{
public:
	void GainOffset(imageData& img, float gain, int offset);
	void GetChannel(const imageData& src, imageData& dst, int channel);
};