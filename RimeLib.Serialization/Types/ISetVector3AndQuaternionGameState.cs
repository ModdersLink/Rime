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
	/// SetVector3AndQuaternionGameState, declared in Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ISetVector3AndQuaternionGameState :
		ISetAntGameStateData
	{
		/// <remarks>
		/// Value: 'LinearTransform' in Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Morrison, Blittable in Madden26.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Madden26, Morrison.<br/>
		/// </remarks>
		ILinearTransform Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateVec: 'AntRef' in Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Madden25, Madden26, Morrison.<br/>
		/// Default: { AssetRef: null } in Madden26, Morrison.<br/>
		/// </remarks>
		IAntRef GameStateVec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateQuat: 'AntRef' in Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Madden25, Madden26, Morrison.<br/>
		/// Default: { AssetRef: null } in Madden26, Morrison.<br/>
		/// </remarks>
		IAntRef GameStateQuat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
