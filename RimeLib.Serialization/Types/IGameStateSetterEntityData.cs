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
	/// GameStateSetterEntityData, declared in Excalibur, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface IGameStateSetterEntityData :
		IEntityData,
		IGameEntityData
	{
		/// <remarks>
		/// GameSateValues: 'GameStateData[]' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		IList<IGameStateData?> GameSateValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunOnce: 'Boolean' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: false in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		bool RunOnce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
