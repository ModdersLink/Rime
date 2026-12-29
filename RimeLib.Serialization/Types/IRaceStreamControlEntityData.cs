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
	/// RaceStreamControlEntityData, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IRaceStreamControlEntityData :
		IEntityData
	{
		/// <remarks>
		/// SubWorldInfos: 'RaceStreamSubWorldInfo[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IRaceStreamSubWorldInfo> SubWorldInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultStartTransform: 'LinearTransform' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Genesis, Jupiter.<br/>
		/// </remarks>
		ILinearTransform DefaultStartTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOnStartup: 'Boolean' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: true in Genesis, Jupiter.<br/>
		/// </remarks>
		bool EnableOnStartup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
