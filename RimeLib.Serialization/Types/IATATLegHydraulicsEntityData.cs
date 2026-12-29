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
	/// ATATLegHydraulicsEntityData, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IATATLegHydraulicsEntityData :
		IEntityData,
		IGameplayQueryBaseEntityData
	{
		/// <remarks>
		/// Direction: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float Direction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalParentOffset: 'LinearTransform' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Walrus, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform LocalParentOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAtTransform: 'LinearTransform' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Walrus, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform LookAtTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentTransform: 'LinearTransform' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Walrus, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform ParentTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
