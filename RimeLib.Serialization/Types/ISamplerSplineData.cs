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
	/// SamplerSplineData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISamplerSplineData :
		ICustomSplineData
	{
		/// <remarks>
		/// Realm: 'Realm' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2 in Contact.<br/>
		/// </remarks>
		new Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Normals: 'Vec3[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		new IList<IVec3> Normals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntityData: 'SamplerSplineEntityData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISamplerSplineEntityData? EntityData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
