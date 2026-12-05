using CommunityToolkit.Mvvm.Messaging.Messages;

namespace CrossCam.Model;

public class VolumeButtonPressedMessage : ValueChangedMessage<bool>
{
    public VolumeButtonPressedMessage(bool value) : base(value) { }
}