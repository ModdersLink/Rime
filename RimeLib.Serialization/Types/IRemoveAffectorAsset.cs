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
	/// RemoveAffectorAsset, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IRemoveAffectorAsset :
		IAffectorAsset
	{
		/// <remarks>
		/// RankData: 'RemoveAffectorData[]' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IRemoveAffectorData> RankData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemovePolicy: 'RemoveAffectorPolicy' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		RemoveAffectorPolicy RemovePolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyRemoveAffectorsIfZeroCombines: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool OnlyRemoveAffectorsIfZeroCombines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
