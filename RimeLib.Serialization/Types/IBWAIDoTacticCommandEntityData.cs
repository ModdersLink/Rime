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
	/// BWAIDoTacticCommandEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWAIDoTacticCommandEntityData :
		IEntityData
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in DAI.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TacticCommand: 'TacticsCommandData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITacticsCommandData? TacticCommand
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RetryInterval: 'UInt16' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2 in DAI.<br/>
		/// </remarks>
		ushort RetryInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueueIfBlocked: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool QueueIfBlocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RetryOnFailed: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool RetryOnFailed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RetryOnAborted: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool RetryOnAborted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
