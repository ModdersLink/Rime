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
	/// BWCSMAction_InteractionProgress, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_InteractionProgress :
		IBWCSMAction
	{
		/// <remarks>
		/// ProgressOverride: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? ProgressOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressEndValue: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float ProgressEndValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressStartValue: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float ProgressStartValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
