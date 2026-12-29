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
	/// DNNImporter, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IDNNImporter :
		IAntAsset
	{
		/// <summary>
		/// The type of DNNImporter.Network, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDNNAsset?: 'DNNAsset' from FC25.<br/>
		/// Void: 'Void' from FC26.<br/>
		/// </remarks>
		public union NetworkUnion(IDNNAsset?, Void);

		/// <remarks>
		/// Network: 'DNNAsset' in FC25, 'Void' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		NetworkUnion Network
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
