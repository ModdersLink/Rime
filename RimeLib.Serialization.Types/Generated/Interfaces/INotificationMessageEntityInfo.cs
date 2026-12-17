///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>NotificationMessageEntityInfo, in Havana, Warsaw.</summary>
public interface INotificationMessageEntityInfo : IMessageEntityInfo
{
	/// <summary>In Havana.</summary>
	int AudioId { get; set; }
	/// <summary>In Havana.</summary>
	string BackgroundTextureId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MessageSid { get; set; }
	/// <summary>In Havana.</summary>
	string TextureId { get; set; }
	/// <summary>In Havana.</summary>
	int TransitionId { get; set; }
}
