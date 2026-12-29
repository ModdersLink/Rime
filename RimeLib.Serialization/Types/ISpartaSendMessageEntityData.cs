///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// SpartaSendMessageEntityData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface ISpartaSendMessageEntityData :
		IEntityData
	{
		/// <remarks>
		/// PayloadField: 'PayloadFieldDefinition' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// Default: { Name: "", TypeNameHash: 0, PayloadFieldType: 0, JsMessageType: "" } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IPayloadFieldDefinition PayloadField
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
