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
	/// BoolProvider_ArcRange, declared in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IBoolProvider_ArcRange :
		IBoolProvider
	{
		/// <remarks>
		/// Source: 'TransformProvider' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ITransformProvider? Source
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArcOffset: 'FloatProvider' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFloatProvider? ArcOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistance: 'FloatProvider' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFloatProvider? MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'TransformProvider' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ITransformProvider? Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistance: 'FloatProvider' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFloatProvider? MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArcSize: 'FloatProvider' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IFloatProvider? ArcSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Test2D: 'Boolean' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Madden25, Morrison, Blittable in Glacier, Madden26.<br/>
		/// Default: false in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool Test2D
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualDebugTime: 'Float32' in Glacier, Morrison.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1.0 in Glacier, Morrison.<br/>
		/// </remarks>
		float VisualDebugTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
