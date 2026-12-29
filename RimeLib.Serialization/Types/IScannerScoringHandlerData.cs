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
	/// ScannerScoringHandlerData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IScannerScoringHandlerData :
		IScoringHandlerData
	{
		/// <remarks>
		/// ScannerStatsCategoryTree: 'StatCategoriesScannerTree' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IStatCategoriesScannerTree? ScannerStatsCategoryTree
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSoldierStatsCategoryCode: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "" in Havana.<br/>
		/// </remarks>
		string DefaultSoldierStatsCategoryCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
