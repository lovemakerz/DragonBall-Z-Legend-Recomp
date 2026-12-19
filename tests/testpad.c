#include <SDL3/SDL.h>
#include <assert.h>
void simulate(int buttons){
 static SDL_Joystick *js;
 if(!js){
  SDL_VirtualJoystickDesc d;
  SDL_INIT_INTERFACE(&d);
  d.type=SDL_JOYSTICK_TYPE_GAMEPAD;
  d.naxes=SDL_GAMEPAD_AXIS_COUNT;
  d.nbuttons=SDL_GAMEPAD_BUTTON_COUNT;
  assert(SDL_AttachVirtualJoystick(&d));
  SDL_VirtualJoystickTouchpadDesc touch[2]={{.nfingers=1},{.nfingers=1}};
  d.name="Steam Controller test";d.vendor_id=0x28de;d.ntouchpads=2;d.touchpads=touch;
  js=SDL_OpenJoystick(SDL_AttachVirtualJoystick(&d));
  assert(js);
 }
 SDL_SetJoystickVirtualButton(js,SDL_GAMEPAD_BUTTON_START,buttons&1);
 SDL_SetJoystickVirtualButton(js,SDL_GAMEPAD_BUTTON_BACK,buttons&2);
 SDL_SetJoystickVirtualTouchpad(js,0,0,buttons&4,.05f,.95f,1);
 SDL_UpdateGamepads();
}
