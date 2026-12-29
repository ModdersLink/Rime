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
	/// ForceMeterComponentData, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IForceMeterComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Events: 'ForceMeterComponentEvent[]' in Walrus, Whiteshark.<br/>
		/// Flags: none in Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IForceMeterComponentEvent> Events
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMultiplier: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float DamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Max: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 100.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float Max
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
