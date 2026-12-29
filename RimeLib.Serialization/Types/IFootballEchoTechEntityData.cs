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
	/// FootballEchoTechEntityData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IFootballEchoTechEntityData :
		IEntityData
	{
		/// <remarks>
		/// EchoMetadataList: 'EchoMetadata[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IEchoMetadata> EchoMetadataList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleRefTable: 'BundleRefTable' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IBundleRefTable? BundleRefTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
