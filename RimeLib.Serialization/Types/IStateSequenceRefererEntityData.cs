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
	/// StateSequenceRefererEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IStateSequenceRefererEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of StateSequenceRefererEntityData.Sequence, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStateSequenceBlueprint?: 'StateSequenceBlueprint' from Genesis.<br/>
		/// IBlueprint?: 'Blueprint' from Roboto.<br/>
		/// </remarks>
		public union SequenceUnion(IStateSequenceBlueprint?, IBlueprint?);

		/// <remarks>
		/// Sequence: 'StateSequenceBlueprint' in Genesis, 'Blueprint' in Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		SequenceUnion Sequence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Roboto.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
