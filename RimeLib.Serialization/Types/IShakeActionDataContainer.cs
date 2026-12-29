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
	/// ShakeActionDataContainer, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IShakeActionDataContainer :
		IActionDataContainer
	{
		/// <remarks>
		/// Duration: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shake: 'ShakeData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IShakeData? Shake
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
