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
	/// UIButtonState, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca.<br/>
	/// </remarks>
	public interface IUIButtonState
	{
		/// <remarks>
		/// Color: 'Vec3' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca.<br/>
		/// </remarks>
		IVec3 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchTrue: 'UIButtonStateMatchValue[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<UIButtonStateMatchValue> MatchTrue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchFalse: 'UIButtonStateMatchValue[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<UIButtonStateMatchValue> MatchFalse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Opacity: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float Opacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
