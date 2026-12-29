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
	/// PrototypeTriggerQueryComponent, declared in Kingston, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston, Talladega.<br/>
	/// </remarks>
	public interface IPrototypeTriggerQueryComponent :
		IEcsComponent
	{
		/// <remarks>
		/// Preset: 'PhysicsQueryPreset' in Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: -1980983591 in Kingston, Talladega.<br/>
		/// </remarks>
		PhysicsQueryPreset Preset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumDistance: 'Float32' in Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: 0.0 in Kingston, Talladega.<br/>
		/// </remarks>
		float MaximumDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Distance: 'Float32' in Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Talladega.<br/>
		/// Default: -1.0 in Kingston, Talladega.<br/>
		/// </remarks>
		float Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClosestEntity: 'EcsEntityHandle' in Kingston, Talladega.<br/>
		/// Flags: Blittable in Kingston, Talladega.<br/>
		/// Default: { State: 0 } in Kingston, Talladega.<br/>
		/// </remarks>
		IEcsEntityHandle ClosestEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Overlaps: 'TriggerQueryComponentResultPair[]' in Kingston, Talladega.<br/>
		/// Flags: none in Kingston, Talladega.<br/>
		/// </remarks>
		IList<ITriggerQueryComponentResultPair> Overlaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
