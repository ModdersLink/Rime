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
	/// AIAwareness, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IAIAwareness :
		IAsset
	{
		/// <remarks>
		/// SuspicionSettings: 'SuspicionSettings' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { _field_0x823b0cc6: { Points: null }, _field_0xe4feabfd: { Points: null } } in Kingston.<br/>
		/// </remarks>
		ISuspicionSettings SuspicionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwarenessViewDistance: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 100.0 in Kingston.<br/>
		/// </remarks>
		float AwarenessViewDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwarenessEnabled: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool AwarenessEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
